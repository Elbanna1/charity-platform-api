using System;
using System.Collections.Generic;

namespace Shared.DTOs.Community
{
    public class PostResponseDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string PostType { get; set; } = string.Empty;
        public int? CampaignId { get; set; }
        public string? CampaignTitle { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public string? UserProfilePicture { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePostDto
    {
        public string Content { get; set; } = string.Empty;
        public Microsoft.AspNetCore.Http.IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; }
        public string PostType { get; set; } = "General";
        public int? CampaignId { get; set; }
    }

    public class CommentDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public string? UserProfilePicture { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCommentDto
    {
        public int PostId { get; set; }
        public string Content { get; set; } = string.Empty;
    }

    public class ReactionDto
    {
        public int PostId { get; set; }
        public string ReactionType { get; set; } = "Like";
    }
}
