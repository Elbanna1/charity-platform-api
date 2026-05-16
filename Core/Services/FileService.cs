using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Service.Abstraction;
using Domain.Exceptions;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".pdf" };
        private readonly long _maxFileSize = 5 * 1024 * 1024;

        public FileService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("الملف فارغ أو غير موجود.");

            if (file.Length > _maxFileSize)
                throw new BadRequestException($"حجم الملف كبير جداً. الحد الأقصى هو {_maxFileSize / 1024 / 1024} ميجا.");

            // 1. إضافة beneficiaries للقائمة المسموحة
            var allowedFolders = new[] { "campaigns", "users", "certificates", "support", "community", "challenges", "volunteering", "beneficiaries" };

            var baseFolder = folderName.Split('/')[0].ToLower();
            if (!allowedFolders.Contains(baseFolder))
                throw new BadRequestException("مجلد الرفع غير صالح.");

            // 2. التأكد من وجود مجلد wwwroot/uploads
            string uploadsRoot = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsRoot))
                Directory.CreateDirectory(uploadsRoot);

            // 3. تحديد مسار المجلد النهائي
            string targetFolder = Path.Combine(uploadsRoot, folderName);
            if (!Directory.Exists(targetFolder))
                Directory.CreateDirectory(targetFolder);

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!_allowedExtensions.Contains(extension))
                throw new BadRequestException("نوع الملف غير مسموح به. المسموح فقط: " + string.Join(", ", _allowedExtensions));

            string fileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(targetFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // إرجاع المسار النسبي لحفظه في الداتا بيز
            return Path.Combine("uploads", folderName, fileName).Replace("\\", "/");
        }

        public void DeleteFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            string filePath = Path.Combine(_webHostEnvironment.WebRootPath, fileName.Replace("/", "\\"));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}