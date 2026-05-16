using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Service.Abstraction;
using Shared.DTOs.Community;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class CommunityService : ICommunityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAIService _aiService;
        private readonly IRealTimeService _realTimeService;
        private readonly IGamificationService _gamificationService;

        private readonly IFileService _fileService;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        public CommunityService(IUnitOfWork unitOfWork, IMapper mapper, IAIService aiService, IRealTimeService realTimeService, IGamificationService gamificationService, IFileService fileService, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _aiService = aiService;
            _realTimeService = realTimeService;
            _gamificationService = gamificationService;
            _fileService = fileService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<PostResponseDto> CreatePostAsync(string userId, CreatePostDto request)
        {
            // AI Auto-moderation
            bool isHidden = false;
            try
            {
                var moderation = await _aiService.ModerateContentAsync(request.Content);
                isHidden = !moderation.IsApproved;
            }
            catch
            {
                // Proceed without auto-moderation if AI service fails
            }

            var post = _mapper.Map<CommunityPost>(request);
            post.UserId = userId;
            post.IsHidden = isHidden;
            post.CreatedAt = DateTime.UtcNow;

            if (request.ImageFile != null)
            {
                post.ImageUrl = await _fileService.UploadFileAsync(request.ImageFile, "community");
            }

            await _unitOfWork.Repository<CommunityPost, int>().AddAsync(post);
            await _unitOfWork.CompleteAsync();

            // Award XP for community engagement
            if (!post.IsHidden)
            {
                await _gamificationService.AwardXPAsync(userId, 50, "Community Post");
            }

            // Broadcast if it's a success story
            if (post.PostType == "SuccessStory" && !post.IsHidden)
            {
                await _realTimeService.SendPersonalUpdateAsync(userId, "قصة نجاح جديدة", "تم نشر قصة نجاحك في المجتمع!");
            }

            return await GetPostByIdAsync(post.Id);
        }

        public async Task<IEnumerable<PostResponseDto>> GetFeedAsync(int page = 1, int pageSize = 10, string? type = null)
        {
            var query = _unitOfWork.Repository<CommunityPost, int>()
                .GetTable()
                .Include(p => p.User)
                .Include(p => p.Campaign)
                .Include(p => p.Reactions)
                .Include(p => p.Comments)
                .Where(p => !p.IsHidden)
                .OrderByDescending(p => p.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(p => p.PostType == type);
            }

            var posts = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var dtos = _mapper.Map<IEnumerable<PostResponseDto>>(posts);
            return FormatImageUrls(dtos);
        }

        public async Task<IEnumerable<PostResponseDto>> GetCampaignDiscussionAsync(int campaignId)
        {
            var posts = await _unitOfWork.Repository<CommunityPost, int>()
                .GetTable()
                .Include(p => p.User)
                .Include(p => p.Reactions)
                .Include(p => p.Comments)
                .Where(p => p.CampaignId == campaignId && !p.IsHidden)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var dtos = _mapper.Map<IEnumerable<PostResponseDto>>(posts);
            return FormatImageUrls(dtos);
        }

        public async Task<CommentDto> AddCommentAsync(string userId, CreateCommentDto request)
        {
            // AI Auto-moderation
            bool isHidden = false;
            try
            {
                var moderation = await _aiService.ModerateContentAsync(request.Content);
                isHidden = !moderation.IsApproved;
            }
            catch { }

            var comment = _mapper.Map<Comment>(request);
            comment.UserId = userId;
            comment.IsHidden = isHidden;
            comment.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Comment, int>().AddAsync(comment);
            await _unitOfWork.CompleteAsync();

            // Award XP for engagement
            if (!comment.IsHidden)
            {
                await _gamificationService.AwardXPAsync(userId, 10, "Community Comment");
            }

            return _mapper.Map<CommentDto>(await _unitOfWork.Repository<Comment, int>()
                .GetTable()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == comment.Id));
        }

        public async Task<IEnumerable<CommentDto>> GetPostCommentsAsync(int postId)
        {
            var comments = await _unitOfWork.Repository<Comment, int>()
                .GetTable()
                .Include(c => c.User)
                .Where(c => c.PostId == postId && !c.IsHidden)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            var dtos = _mapper.Map<IEnumerable<CommentDto>>(comments);
            return FormatCommentImageUrls(dtos);
        }

        public async Task<bool> ReactToPostAsync(string userId, ReactionDto request)
        {
            var existing = await _unitOfWork.Repository<Reaction, int>().GetTable()
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == request.PostId);

            if (existing != null)
            {
                if (existing.ReactionType == request.ReactionType)
                {
                    _unitOfWork.Repository<Reaction, int>().Delete(existing);
                }
                else
                {
                    existing.ReactionType = request.ReactionType;
                    _unitOfWork.Repository<Reaction, int>().Update(existing);
                }
            }
            else
            {
                var reaction = new Reaction
                {
                    PostId = request.PostId,
                    UserId = userId,
                    ReactionType = request.ReactionType
                };
                await _unitOfWork.Repository<Reaction, int>().AddAsync(reaction);
            }

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleModerationStatusAsync(int postId, bool isHidden)
        {
            var post = await _unitOfWork.Repository<CommunityPost, int>().GetByIdAsync(postId);
            if (post == null) throw new NotFoundException("البوست مش موجود.");

            post.IsHidden = isHidden;
            post.IsModerated = true;
            _unitOfWork.Repository<CommunityPost, int>().Update(post);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        private async Task<PostResponseDto> GetPostByIdAsync(int id)
        {
            var post = await _unitOfWork.Repository<CommunityPost, int>()
                .GetTable()
                .Include(p => p.User)
                .Include(p => p.Campaign)
                .Include(p => p.Reactions)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) throw new NotFoundException("البوست مش موجود.");
            var dto = _mapper.Map<PostResponseDto>(post);
            return FormatImageUrls(new[] { dto }).First();
        }

        private IEnumerable<PostResponseDto> FormatImageUrls(IEnumerable<PostResponseDto> dtos)
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null) return dtos;

            var baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";
            foreach (var dto in dtos)
            {
                if (!string.IsNullOrEmpty(dto.ImageUrl) && !dto.ImageUrl.StartsWith("http"))
                    dto.ImageUrl = $"{baseUrl}/{dto.ImageUrl.TrimStart('/')}";
                
                if (!string.IsNullOrEmpty(dto.UserProfilePicture) && !dto.UserProfilePicture.StartsWith("http"))
                    dto.UserProfilePicture = $"{baseUrl}/{dto.UserProfilePicture.TrimStart('/')}";
            }
            return dtos;
        }

        private IEnumerable<CommentDto> FormatCommentImageUrls(IEnumerable<CommentDto> dtos)
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null) return dtos;

            var baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";
            foreach (var dto in dtos)
            {
                if (!string.IsNullOrEmpty(dto.UserProfilePicture) && !dto.UserProfilePicture.StartsWith("http"))
                    dto.UserProfilePicture = $"{baseUrl}/{dto.UserProfilePicture.TrimStart('/')}";
            }
            return dtos;
        }
    }
}
