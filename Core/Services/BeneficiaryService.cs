using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Service.Abstraction;
using Shared.DTOs.Beneficiary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IAIService _aiService;

        public BeneficiaryService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IFileService fileService,
            IAIService aiService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileService = fileService;
            _aiService = aiService;
        }

        public async Task<SupportRequestResponseDto> ApplyForSupportAsync(string beneficiaryId, ApplySupportDto request)
        {
            // 1. Business Validations
            if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Length < 20)
                throw new BadRequestException("سبب الدعم يجب ألا يقل عن 20 حرفاً.");

            var user = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(beneficiaryId);
            if (user == null)
                throw new NotFoundException("المستخدم غير موجود.");

            // Organizations submit through OrganizationController and skip the
            // National-ID check entirely. Individual beneficiaries must complete
            // their profile (phone + national ID) before applying.
            if (user.Role == UserRole.Beneficiary)
            {
                if (string.IsNullOrWhiteSpace(user.PhoneNumber) || string.IsNullOrWhiteSpace(user.NationalId))
                    throw new BadRequestException("برجاء استكمال بيانات ملفك الشخصي (الرقم القومي ورقم الهاتف) قبل تقديم الطلب.");
            }

            // التحقق من وجود الملف الواحد
            if (request.Document == null)
                throw new BadRequestException("يجب إرفاق مستند إثبات الحالة (صورة).");

            // 2. Prevent Multiple Pending Requests
            var hasPendingRequest = await _unitOfWork.Repository<SupportRequest, int>().GetTable()
                .AnyAsync(r => r.BeneficiaryId == beneficiaryId && r.Status == "Pending");

            if (hasPendingRequest)
                throw new BadRequestException("لديك طلب دعم قيد المراجعة بالفعل. لا يمكنك تقديم طلب جديد حالياً.");

            // 3. Create Request — DTO fields can be null (org form omits some);
            // coalesce so the entity's non-nullable string columns stay populated.
            var supportRequest = new SupportRequest
            {
                BeneficiaryId = beneficiaryId,
                RequestType = request.RequestType ?? string.Empty,
                DesiredCampaignType = request.DesiredCampaignType,
                Title = request.Title ?? string.Empty,
                Description = request.Description ?? string.Empty,
                CaseDetails = request.CaseDetails ?? string.Empty,
                RequestedAmount = request.RequestedAmount,
                UrgencyLevel = string.IsNullOrWhiteSpace(request.UrgencyLevel) ? "Medium" : request.UrgencyLevel,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<SupportRequest, int>().AddAsync(supportRequest);
            await _unitOfWork.CompleteAsync();

            // 4. Upload Single Document (تم إزالة الـ for loop)
            var url = await _fileService.UploadFileAsync(request.Document, "beneficiaries");

            var document = new SupportRequestDocument
            {
                SupportRequestId = supportRequest.Id,
                FileUrl = url,
                FileType = request.Document.ContentType,
                DocumentType = string.IsNullOrWhiteSpace(request.DocumentType) ? "Other" : request.DocumentType,
                UploadedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<SupportRequestDocument, int>().AddAsync(document);
            await _unitOfWork.CompleteAsync();

            // 5. Trigger AI Analysis
            try
            {
                await AnalyzeCaseAsync(supportRequest.Id);
            }
            catch { /* Ignore AI failure */ }

            return _mapper.Map<SupportRequestResponseDto>(supportRequest);
        }

        public async Task<IEnumerable<SupportRequestResponseDto>> GetMyRequestsAsync(string beneficiaryId)
        {
            var requests = await _unitOfWork.Repository<SupportRequest, int>().GetTable()
                .Include(r => r.Documents)
                .Where(r => r.BeneficiaryId == beneficiaryId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SupportRequestResponseDto>>(requests);
        }

        public async Task<SupportRequestResponseDto> GetRequestByIdAsync(string beneficiaryId, int requestId)
        {
            var request = await _unitOfWork.Repository<SupportRequest, int>().GetTable()
                .Include(r => r.Documents)
                .FirstOrDefaultAsync(r => r.Id == requestId && r.BeneficiaryId == beneficiaryId);

            if (request == null) throw new NotFoundException("الطلب غير موجود.");

            return _mapper.Map<SupportRequestResponseDto>(request);
        }

        public async Task<bool> UpdateRequestAsync(string beneficiaryId, int requestId, UpdateSupportRequestDto request)
        {
            var existing = await _unitOfWork.Repository<SupportRequest, int>().GetTable()
                .FirstOrDefaultAsync(r => r.Id == requestId && r.BeneficiaryId == beneficiaryId);

            if (existing == null) throw new NotFoundException("الطلب غير موجود.");

            if (existing.Status == "UnderReview")
                throw new BadRequestException("لا يمكن تعديل الطلب، فهو قيد المراجعة حالياً من الإدارة.");

            if (existing.Status == "Approved" || existing.Status == "Rejected")
                throw new BadRequestException($"لا يمكن تعديل الطلب لأن حالته النهائية: {existing.Status}.");

            _mapper.Map(request, existing);
            existing.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<SupportRequest, int>().Update(existing);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> AcknowledgeMoreInfoAsync(string beneficiaryId, int requestId)
        {
            var existing = await _unitOfWork.Repository<SupportRequest, int>().GetTable()
                .FirstOrDefaultAsync(r => r.Id == requestId && r.BeneficiaryId == beneficiaryId);

            if (existing == null) throw new NotFoundException("الطلب غير موجود.");

            if (existing.Status != "MoreInfoRequired")
                throw new BadRequestException("لا يمكن تأكيد الإطلاع إلا على طلب يحتاج معلومات إضافية.");

            existing.Status = "Pending";
            existing.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<SupportRequest, int>().Update(existing);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<BeneficiaryDashboardDto> GetDashboardAsync(string beneficiaryId)
        {
            var requests = await _unitOfWork.Repository<SupportRequest, int>().GetTable()
                .Where(r => r.BeneficiaryId == beneficiaryId)
                .ToListAsync();

            var latestRequest = requests.OrderByDescending(r => r.CreatedAt).FirstOrDefault();

            return new BeneficiaryDashboardDto
            {
                TotalRequests = requests.Count,
                PendingRequestsCount = requests.Count(r => r.Status == "Pending"),
                ApprovedRequestsCount = requests.Count(r => r.Status == "Approved"),
                RejectedRequestsCount = requests.Count(r => r.Status == "Rejected"),
                UnderReviewRequestsCount = requests.Count(r => r.Status == "UnderReview"),
                LatestRequestStatus = latestRequest?.Status ?? "لا توجد طلبات",
                TotalReceivedDonations = 0m,
                RecentRequests = _mapper.Map<List<SupportRequestResponseDto>>(
                    requests.OrderByDescending(r => r.CreatedAt).Take(5))
            };
        }

        public async Task<BeneficiaryProfileDto> GetProfileAsync(string beneficiaryId)
        {
            var user = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(beneficiaryId);
            if (user == null) throw new NotFoundException("المستخدم غير موجود.");

            return new BeneficiaryProfileDto
            {
                FullName = user.FullName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber!,
                NationalId = user.NationalId,
                ProfilePictureUrl = user.ProfilePictureUrl,
                IsVerified = user.Status == "Active"
            };
        }

        public async Task<bool> UpdateProfileAsync(string beneficiaryId, BeneficiaryProfileDto request)
        {
            var user = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(beneficiaryId);
            if (user == null) throw new NotFoundException("المستخدم غير موجود.");

            user.FullName = request.FullName;
            user.PhoneNumber = request.PhoneNumber;
            user.NationalId = request.NationalId;

            _unitOfWork.Repository<ApplicationUser, string>().Update(user);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<string> AnalyzeCaseAsync(int requestId)
        {
            var request = await _unitOfWork.Repository<SupportRequest, int>().GetByIdAsync(requestId);
            if (request == null) throw new NotFoundException("الطلب غير موجود.");

            var analysisResult = await _aiService.AnalyzeBeneficiaryRequestAsync(request.CaseDetails);

            string formattedAnalysis =
                $"📌 **الملخص:** {analysisResult.Summary}\n" +
                $"⚠️ **مستوى الأهمية:** {analysisResult.UrgencyLevel}\n" +
                $"📈 **درجة الأولوية (Priority Score):** {analysisResult.RiskScore}/100\n" +
                $"🚨 **مؤشرات احتيال (Fraud):** {(analysisResult.IsFake ? "نعم - حالة مشبوهة" : "لا يوجد")}\n\n" +
                $"🔍 **التحليل المفصل:** {analysisResult.Analysis}";

            request.AIAnalysisResult = formattedAnalysis;
            request.UrgencyLevel = analysisResult.UrgencyLevel;

            _unitOfWork.Repository<SupportRequest, int>().Update(request);
            await _unitOfWork.CompleteAsync();

            return formattedAnalysis;
        }
    }
}