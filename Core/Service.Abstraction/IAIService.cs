using Shared.DTOs.AI;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IAIService
    {
        Task<AIAnalysisResponseDto> AnalyzeBeneficiaryRequestAsync(string caseDescription);
        Task<int> CreateConversationAsync(string userId, string title);
        Task<List<ChatMessageDto>> GetConversationHistoryAsync(int conversationId, string userId);
        Task<string> GetChatResponseAsync(int conversationId, string userMessage);

        Task<AIModerationResponseDto> ModerateContentAsync(string content);
    }
}