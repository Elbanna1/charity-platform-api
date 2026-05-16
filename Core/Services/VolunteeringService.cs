using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Service.Abstraction;
using Shared.DTOs.Volunteering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class VolunteeringService : IVolunteeringService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRealTimeService _realTimeService;
        private readonly IGamificationService _gamificationService;

        public VolunteeringService(
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            IFileService fileService,
            IHttpContextAccessor httpContextAccessor,
            IRealTimeService realTimeService, 
            IGamificationService gamificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileService = fileService;
            _httpContextAccessor = httpContextAccessor;
            _realTimeService = realTimeService;
            _gamificationService = gamificationService;
        }

        private string GetBaseUrl()
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            return request != null ? $"{request.Scheme}://{request.Host}{request.PathBase}" : string.Empty;
        }

        private void FixImageUrls(OpportunityResponseDto dto)
        {
            var baseUrl = GetBaseUrl();
            if (string.IsNullOrEmpty(baseUrl)) return;

            if (!string.IsNullOrEmpty(dto.CoverImageUrl) && !dto.CoverImageUrl.StartsWith("http"))
            {
                dto.CoverImageUrl = $"{baseUrl}/{dto.CoverImageUrl.TrimStart('/')}";
            }

            for (int i = 0; i < dto.GalleryImageUrls.Count; i++)
            {
                if (!string.IsNullOrEmpty(dto.GalleryImageUrls[i]) && !dto.GalleryImageUrls[i].StartsWith("http"))
                {
                    dto.GalleryImageUrls[i] = $"{baseUrl}/{dto.GalleryImageUrls[i].TrimStart('/')}";
                }
            }
        }

        public async Task<OpportunityResponseDto> CreateOpportunityAsync(CreateOpportunityDto request)
        {
            var opportunity = _mapper.Map<VolunteeringOpportunity>(request);
            opportunity.Status = "Open";
            opportunity.JoinedVolunteers = 0;

            if (request.CoverImage != null)
            {
                opportunity.CoverImageUrl = await _fileService.UploadFileAsync(request.CoverImage, "volunteering");
            }

            if (request.GalleryImages != null && request.GalleryImages.Any())
            {
                foreach (var file in request.GalleryImages)
                {
                    var imageUrl = await _fileService.UploadFileAsync(file, "volunteering/gallery");
                    opportunity.GalleryImages.Add(new VolunteeringImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = opportunity.GalleryImages.Count + 1
                    });
                }
            }

            await _unitOfWork.Repository<VolunteeringOpportunity, int>().AddAsync(opportunity);
            await _unitOfWork.CompleteAsync();

            return await GetOpportunityByIdAsync(opportunity.Id);
        }

        public async Task<bool> UpdateOpportunityAsync(int id, UpdateOpportunityDto request)
        {
            var opportunity = await _unitOfWork.Repository<VolunteeringOpportunity, int>()
                .GetTable()
                .Include(o => o.GalleryImages)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (opportunity == null)
                throw new NotFoundException("فرصة التطوع هذه غير موجودة.");

            _mapper.Map(request, opportunity);

            if (request.CoverImage != null)
            {
                if (!string.IsNullOrEmpty(opportunity.CoverImageUrl))
                    _fileService.DeleteFile(opportunity.CoverImageUrl, "volunteering");
                
                opportunity.CoverImageUrl = await _fileService.UploadFileAsync(request.CoverImage, "volunteering");
            }

            if (request.GalleryImages != null && request.GalleryImages.Any())
            {
                // For simplicity, we add new images. In a real-world app, you might want to manage (delete/replace) specific ones.
                foreach (var file in request.GalleryImages)
                {
                    var imageUrl = await _fileService.UploadFileAsync(file, "volunteering/gallery");
                    opportunity.GalleryImages.Add(new VolunteeringImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = opportunity.GalleryImages.Count + 1
                    });
                }
            }

            _unitOfWork.Repository<VolunteeringOpportunity, int>().Update(opportunity);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<IEnumerable<OpportunityResponseDto>> GetAllOpportunitiesAsync()
        {
            var opportunities = await _unitOfWork.Repository<VolunteeringOpportunity, int>()
                .GetTable()
                .Include(o => o.GalleryImages)
                .ToListAsync();

            var dtos = _mapper.Map<IEnumerable<OpportunityResponseDto>>(opportunities);
            foreach (var dto in dtos) FixImageUrls(dto);
            return dtos;
        }

        public async Task<OpportunityResponseDto> GetOpportunityByIdAsync(int id)
        {
            var opportunity = await _unitOfWork.Repository<VolunteeringOpportunity, int>()
                .GetTable()
                .Include(o => o.GalleryImages)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (opportunity == null)
                throw new NotFoundException("فرصة التطوع هذه غير موجودة.");

            var dto = _mapper.Map<OpportunityResponseDto>(opportunity);
            FixImageUrls(dto);
            return dto;
        }

        public async Task<bool> ApplyForOpportunityAsync(string volunteerId, int opportunityId)
        {
            var opportunity = await _unitOfWork.Repository<VolunteeringOpportunity, int>().GetByIdAsync(opportunityId);

            if (opportunity == null)
                throw new NotFoundException("الفرصة غير موجودة.");

            if (opportunity.Status != "Open" || (opportunity.RequiredVolunteers > 0 && opportunity.JoinedVolunteers >= opportunity.RequiredVolunteers))
                throw new BadRequestException("عذراً، هذه الفرصة مغلقة أو اكتمل العدد المطلوب.");

            var alreadyApplied = await _unitOfWork.Repository<VolunteeringApplication, int>().GetTable()
                .AnyAsync(a => a.VolunteerId == volunteerId && a.OpportunityId == opportunityId);

            if (alreadyApplied)
                throw new BadRequestException("لقد قمت بالتقديم على هذه الفرصة مسبقاً.");

            var application = new VolunteeringApplication
            {
                OpportunityId = opportunityId,
                VolunteerId = volunteerId,
                AppliedAt = DateTime.UtcNow,
                Status = "Pending"
            };

            opportunity.JoinedVolunteers++;
            if (opportunity.RequiredVolunteers > 0 && opportunity.JoinedVolunteers == opportunity.RequiredVolunteers)
                opportunity.Status = "Closed";

            await _unitOfWork.Repository<VolunteeringApplication, int>().AddAsync(application);
            _unitOfWork.Repository<VolunteeringOpportunity, int>().Update(opportunity);
            await _unitOfWork.CompleteAsync();

            // Real-time update for Admins
            await _realTimeService.BroadcastVolunteeringUpdateAsync(new Shared.DTOs.RealTime.VolunteeringUpdateDto
            {
                ApplicationId = application.Id,
                OpportunityId = opportunityId,
                OpportunityTitle = opportunity.Title,
                VolunteerName = "متطوع جديد", // In a real case, fetch full name
                Status = "Pending",
                Timestamp = DateTime.UtcNow
            });

            // Gamification logic
            await _gamificationService.AwardXPAsync(volunteerId, 100, "Volunteering Application");
            await _gamificationService.UpdateVolunteeringStreakAsync(volunteerId);

            return true;
        }

        public async Task<bool> UpdateApplicationStatusAsync(int applicationId, string status)
        {
            var application = await _unitOfWork.Repository<VolunteeringApplication, int>()
                .GetTable()
                .Include(a => a.Opportunity)
                .Include(a => a.Volunteer)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application == null)
                throw new NotFoundException("طلب التقديم غير موجود.");

            application.Status = status;
            _unitOfWork.Repository<VolunteeringApplication, int>().Update(application);
            await _unitOfWork.CompleteAsync();

            // Real-time update for the volunteer and Admins
            await _realTimeService.BroadcastVolunteeringUpdateAsync(new Shared.DTOs.RealTime.VolunteeringUpdateDto
            {
                ApplicationId = application.Id,
                OpportunityId = application.OpportunityId ?? 0,
                OpportunityTitle = application.Opportunity.Title,
                VolunteerName = application.Volunteer.FullName,
                Status = status,
                Timestamp = DateTime.UtcNow
            });

            return true;
        }

        public async Task<bool> CancelApplicationAsync(string volunteerId, int opportunityId)
        {
            var application = await _unitOfWork.Repository<VolunteeringApplication, int>().GetTable()
                .FirstOrDefaultAsync(a => a.VolunteerId == volunteerId && a.OpportunityId == opportunityId);

            if (application == null)
                throw new NotFoundException("لم يتم العثور على طلب تقديم لهذه الفرصة.");

            var opportunity = await _unitOfWork.Repository<VolunteeringOpportunity, int>().GetByIdAsync(opportunityId);
            if (opportunity != null)
            {
                opportunity.JoinedVolunteers--;
                if (opportunity.Status == "Closed") opportunity.Status = "Open";
                _unitOfWork.Repository<VolunteeringOpportunity, int>().Update(opportunity);
            }

            _unitOfWork.Repository<VolunteeringApplication, int>().Delete(application);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<IEnumerable<CertificateDto>> GetMyCertificatesAsync(string volunteerId)
        {
            var certificates = await _unitOfWork.Repository<Certificate, int>().GetTable()
                .Include(c => c.Opportunity)
                .Where(c => c.VolunteerId == volunteerId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CertificateDto>>(certificates);
        }

        public async Task<HoursTrackerDto> GetMyHoursTrackerAsync(string volunteerId)
        {
            var acceptedApplications = await _unitOfWork.Repository<VolunteeringApplication, int>().GetTable()
                .Include(a => a.Opportunity)
                .Where(a => a.VolunteerId == volunteerId && a.Status == "Accepted")
                .ToListAsync();

            double totalHours = acceptedApplications.Sum(a => (a.Opportunity.EndDate - a.Opportunity.StartDate).TotalHours);

            return new HoursTrackerDto
            {
                TotalHours = Math.Round(totalHours, 2),
                CompletedOpportunities = acceptedApplications.Count
            };
        }

        public async Task<IEnumerable<MyApplicationDto>> GetMyApplicationsAsync(string volunteerId)
        {
            var apps = await _unitOfWork.Repository<VolunteeringApplication, int>().GetTable()
                .Include(a => a.Opportunity)
                .Where(a => a.VolunteerId == volunteerId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            return apps.Select(a => new MyApplicationDto
            {
                Id = a.Id,
                OpportunityId = a.OpportunityId,
                OpportunityTitle = a.Opportunity?.Title ?? "—",
                OpportunityLocation = a.Opportunity?.Location ?? "—",
                CoverImageUrl = a.Opportunity?.CoverImageUrl,
                Status = a.Status,
                AppliedAt = a.AppliedAt
            });
        }

        public async Task<IEnumerable<TopVolunteerDto>> GetTopVolunteersAsync(int top = 10)
        {
            top = Math.Clamp(top, 1, 100);

            // Group accepted applications per volunteer to rank by activity.
            var grouped = await _unitOfWork.Repository<VolunteeringApplication, int>().GetTable()
                .Include(a => a.Volunteer)
                .Include(a => a.Opportunity)
                .Where(a => a.Status == "Accepted")
                .GroupBy(a => a.VolunteerId)
                .Select(g => new
                {
                    VolunteerId = g.Key,
                    Count = g.Count(),
                    Volunteer = g.Select(a => a.Volunteer).FirstOrDefault(),
                    Opportunities = g.Select(a => a.Opportunity).Where(o => o != null).ToList()
                })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();

            return grouped.Select(g => new TopVolunteerDto
            {
                VolunteerId = g.VolunteerId,
                FullName = g.Volunteer?.FullName ?? "متطوع",
                Email = g.Volunteer?.Email ?? string.Empty,
                ProfilePictureUrl = g.Volunteer?.ProfilePictureUrl,
                AcceptedApplicationsCount = g.Count,
                TotalHours = (int)g.Opportunities.Sum(o => (o!.EndDate - o.StartDate).TotalHours)
            });
        }

        public async Task<CertificateDto> GrantCertificateAsync(GrantCertificateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.VolunteerId))
                throw new BadRequestException("معرف المتطوع مطلوب.");
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new BadRequestException("عنوان الشهادة مطلوب.");

            var volunteer = await _unitOfWork.Repository<ApplicationUser, string>().GetByIdAsync(request.VolunteerId);
            if (volunteer == null)
                throw new NotFoundException("المتطوع غير موجود.");

            var cert = new Certificate
            {
                VolunteerId = request.VolunteerId,
                Title = request.Title,
                OpportunityId = request.OpportunityId,
                IssuedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Certificate, int>().AddAsync(cert);
            await _unitOfWork.CompleteAsync();

            // Reload with opportunity for the response (if linked).
            var saved = await _unitOfWork.Repository<Certificate, int>().GetTable()
                .Include(c => c.Opportunity)
                .FirstAsync(c => c.Id == cert.Id);

            return _mapper.Map<CertificateDto>(saved);
        }
    }
}