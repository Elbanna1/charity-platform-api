using Shared.DTOs.Community;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface ICommunityService
    {
        Task<PostResponseDto> CreatePostAsync(string userId, CreatePostDto request);
        Task<IEnumerable<PostResponseDto>> GetFeedAsync(int page = 1, int pageSize = 10, string? type = null);
        Task<IEnumerable<PostResponseDto>> GetCampaignDiscussionAsync(int campaignId);
        Task<CommentDto> AddCommentAsync(string userId, CreateCommentDto request);
        Task<IEnumerable<CommentDto>> GetPostCommentsAsync(int postId);
        Task<bool> ReactToPostAsync(string userId, ReactionDto request);
        Task<bool> ToggleModerationStatusAsync(int postId, bool isHidden);
    }
}
