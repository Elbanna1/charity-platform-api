using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Service.Abstraction;
using Shared.DTOs.Campaign;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class CampaignService : ICampaignService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CampaignService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IFileService fileService,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileService = fileService;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetBaseUrl()
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            return request != null ? $"{request.Scheme}://{request.Host}{request.PathBase}" : string.Empty;
        }

        private void FixImageUrls(CampaignResponseDto dto)
        {
            var baseUrl = GetBaseUrl();
            if (!string.IsNullOrEmpty(dto.CoverImageUrl) && !dto.CoverImageUrl.StartsWith("http"))
            {
                dto.CoverImageUrl = $"{baseUrl}/{dto.CoverImageUrl.TrimStart('/')}";
            }
        }

        public async Task<IEnumerable<CampaignResponseDto>> GetAllAsync()
        {
            var campaigns = await _unitOfWork.Repository<Campaign, int>().GetTable()
                .Where(c => !c.IsDeleted && c.Status == "Active")
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<CampaignResponseDto>>(campaigns);
            foreach (var item in result) FixImageUrls(item);
            return result;
        }

        public async Task<CampaignResponseDto?> GetByIdAsync(int id)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetTable()
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (campaign == null) throw new NotFoundException("Campaign not found.");

            var dto = _mapper.Map<CampaignResponseDto>(campaign);
            FixImageUrls(dto);
            return dto;
        }

        public async Task<IEnumerable<CampaignResponseDto>> SearchAsync(string query)
        {
            var campaigns = await _unitOfWork.Repository<Campaign, int>().GetTable()
                .Where(c => !c.IsDeleted && (c.Title.Contains(query) || c.Description.Contains(query)))
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<CampaignResponseDto>>(campaigns);
            foreach (var item in result) FixImageUrls(item);
            return result;
        }

        public async Task<IEnumerable<CampaignCommentDto>> GetCommentsAsync(int id)
        {
            var comments = await _unitOfWork.Repository<CampaignComment, int>().GetTable()
                .Include(c => c.User)
                .Where(c => c.CampaignId == id && !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CampaignCommentDto>>(comments);
        }

        public async Task<IEnumerable<object>> GetDonationsAsync(int id)
        {
            return await _unitOfWork.Repository<Donation, int>().GetTable()
                .Where(d => d.CampaignId == id && !d.IsDeleted)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<CampaignResponseDto> CreateAsync(CreateCampaignDto request)
        {
            var campaign = _mapper.Map<Campaign>(request);
            campaign.Status = "Active";
            campaign.CreatedAt = DateTime.UtcNow;
            // Optional DTO fields may be null — coalesce to satisfy NOT NULL columns.
            campaign.Category ??= string.Empty;
            campaign.Description ??= string.Empty;
            if (string.IsNullOrWhiteSpace(campaign.UrgencyLevel)) campaign.UrgencyLevel = "Normal";
            if (campaign.StartDate == default) campaign.StartDate = DateTime.UtcNow;

            if (request.CoverImage != null)
            {
                campaign.CoverImageUrl = await _fileService.UploadFileAsync(request.CoverImage, "campaigns");
            }

            await _unitOfWork.Repository<Campaign, int>().AddAsync(campaign);
            await _unitOfWork.CompleteAsync();

            var dto = _mapper.Map<CampaignResponseDto>(campaign);
            FixImageUrls(dto);
            return dto;
        }

        public async Task<bool> UpdateAsync(int id, UpdateCampaignDto request)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetByIdAsync(id);
            if (campaign == null) throw new NotFoundException("Campaign not found.");

            _mapper.Map(request, campaign);

            if (request.CoverImage != null)
            {
                if (!string.IsNullOrEmpty(campaign.CoverImageUrl))
                    _fileService.DeleteFile(campaign.CoverImageUrl, "campaigns");

                campaign.CoverImageUrl = await _fileService.UploadFileAsync(request.CoverImage, "campaigns");
            }

            _unitOfWork.Repository<Campaign, int>().Update(campaign);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetByIdAsync(id);
            if (campaign == null) throw new NotFoundException("Campaign not found.");

            campaign.IsDeleted = true;
            _unitOfWork.Repository<Campaign, int>().Update(campaign);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<string> UploadCoverAsync(int id, IFormFile file)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetByIdAsync(id);
            if (campaign == null) throw new NotFoundException("Campaign not found.");

            if (!string.IsNullOrEmpty(campaign.CoverImageUrl))
                _fileService.DeleteFile(campaign.CoverImageUrl, "campaigns");

            campaign.CoverImageUrl = await _fileService.UploadFileAsync(file, "campaigns");
            await _unitOfWork.CompleteAsync();

            return $"{GetBaseUrl()}/{campaign.CoverImageUrl.TrimStart('/')}";
        }

        public async Task<CampaignCommentDto> AddCommentAsync(int id, string userId, CreateCampaignCommentDto request)
        {
            var comment = new CampaignComment
            {
                CampaignId = id,
                UserId = userId,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<CampaignComment, int>().AddAsync(comment);
            await _unitOfWork.CompleteAsync();

            var savedComment = await _unitOfWork.Repository<CampaignComment, int>().GetTable()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == comment.Id);

            return _mapper.Map<CampaignCommentDto>(savedComment);
        }

        public async Task<object> DonateAsync(int id, string userId, decimal amount, string paymentMethod)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetByIdAsync(id);
            if (campaign == null) throw new NotFoundException("Campaign not found.");

            var donation = new Donation
            {
                CampaignId = id,
                DonorId = userId,
                Amount = amount,
                Status = "Pending",
                PaymentMethod = paymentMethod,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Donation, int>().AddAsync(donation);
            await _unitOfWork.CompleteAsync();

            return donation;
        }
        public async Task<bool> ApproveAsync(int id)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetByIdAsync(id);
            if (campaign == null) return false;

            campaign.Status = "Active";
            _unitOfWork.Repository<Campaign, int>().Update(campaign);

            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> RejectAsync(int id, string reason)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetByIdAsync(id);
            if (campaign == null) return false;

            campaign.Status = "Rejected";
            // لو عندك حقل للسبب في الـ Entity ممكن تضيفه هنا
            // campaign.RejectionReason = reason;

            _unitOfWork.Repository<Campaign, int>().Update(campaign);

            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}