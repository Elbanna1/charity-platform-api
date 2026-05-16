using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class CommunityPost : BaseEntity
    {
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string PostType { get; set; } = "General"; // General, SuccessStory, CampaignUpdate
        public int? CampaignId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsModerated { get; set; } = false;
        public bool IsHidden { get; set; } = false;

        public ApplicationUser User { get; set; } = null!;
        public Campaign? Campaign { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
    }

    public class Comment : BaseEntity
    {
        public string Content { get; set; } = string.Empty;
        public int PostId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsModerated { get; set; } = false;
        public bool IsHidden { get; set; } = false;

        public CommunityPost Post { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
    }

    public class Reaction : BaseEntity
    {
        public int? PostId { get; set; }
        public int? CommentId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string ReactionType { get; set; } = "Like"; // Like, Love, Insightful, Support

        public CommunityPost? Post { get; set; }
        public Comment? Comment { get; set; }
        public ApplicationUser User { get; set; } = null!;
    }
}
