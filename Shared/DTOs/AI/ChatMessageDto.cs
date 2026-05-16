using System;

namespace Shared.DTOs.AI
{
    public class ChatMessageDto
    {
        public string Sender { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class ChatRequestDto
    {
        public int? ConversationId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
