using System;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.AI
{
    public class AnalyzeCaseRequestDto
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(8000, MinimumLength = 10)]
        public string Description { get; set; } = string.Empty;
    }

    public class RenameConversationRequestDto
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(120, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;
    }

    public class ChatResponseDto
    {
        public int ConversationId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class ConversationSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public int MessageCount { get; set; }
        public string? Preview { get; set; }
    }
}
