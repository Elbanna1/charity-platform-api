using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.AI;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;

        public AIController(IAIService aiService)
        {
            _aiService = aiService;
        }

        // ==========================================
        // 1. POST /api/AI/analyze-beneficiary-case
        // ==========================================
        [HttpPost("analyze-beneficiary-case")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AnalyzeCase([FromBody] string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return BadRequest();

            var analysis = await _aiService.AnalyzeBeneficiaryRequestAsync(description);
            return Ok(analysis);
        }

        // ==========================================
        // 2. POST /api/AI/chat
        // ==========================================
        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequestDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (request.ConversationId == null || request.ConversationId == 0)
            {
                request.ConversationId = await _aiService.CreateConversationAsync(userId, "محادثة جديدة");
            }

            var response = await _aiService.GetChatResponseAsync(request.ConversationId.Value, request.Message);
            return Ok(new { ConversationId = request.ConversationId, Message = response });
        }

        // ==========================================
        // 3. GET /api/AI/chat/history/{conversationId}
        // ==========================================
        [HttpGet("chat/history/{conversationId}")]
        public async Task<IActionResult> GetChatHistory(int conversationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var history = await _aiService.GetConversationHistoryAsync(conversationId, userId);
            return Ok(history);
        }
    }
}