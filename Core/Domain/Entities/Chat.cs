using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Conversation : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;


        public ApplicationUser User { get; set; } = null!;
        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }

    public class ChatMessage : BaseEntity
    {
        public int ConversationId { get; set; }
        public string Sender { get; set; } = "User"; // User, Assistant
        public string Content { get; set; } = string.Empty;
        public int? TokenUsage { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public Conversation Conversation { get; set; } = null!;
    }
}
