using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Beneficiary;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Beneficiary")] // Strict role-based authorization
    public class BeneficiaryController : ControllerBase
    {
        private readonly IBeneficiaryService _beneficiaryService;

        public BeneficiaryController(IBeneficiaryService beneficiaryService)
        {
            _beneficiaryService = beneficiaryService;
        }

        [HttpPost("apply-support")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Apply([FromForm] ApplySupportDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _beneficiaryService.ApplyForSupportAsync(userId, request);
            return Ok(new { Message = "تم تقديم الطلب بنجاح وهو الآن قيد المراجعة.", Data = result });
        }

        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var requests = await _beneficiaryService.GetMyRequestsAsync(userId);
            return Ok(requests);
        }

        [HttpGet("requests/{id}")]
        public async Task<IActionResult> GetRequest(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var request = await _beneficiaryService.GetRequestByIdAsync(userId, id);
            return Ok(request);
        }

        [HttpPut("requests/{id}")]
        public async Task<IActionResult> UpdateRequest(int id, [FromBody] UpdateSupportRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _beneficiaryService.UpdateRequestAsync(userId, id, request);
            return Ok(new { success = result, Message = "تم تحديث بيانات الطلب بنجاح." });
        }

        [HttpPut("requests/{id}/acknowledge")]
        public async Task<IActionResult> Acknowledge(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var ok = await _beneficiaryService.AcknowledgeMoreInfoAsync(userId, id);
            return Ok(new { success = ok, Message = "تم تأكيد الإطلاع. سنراجع طلبك مرة أخرى." });
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var dashboard = await _beneficiaryService.GetDashboardAsync(userId);
            return Ok(dashboard);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _beneficiaryService.GetProfileAsync(userId);
            return Ok(profile);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] BeneficiaryProfileDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _beneficiaryService.UpdateProfileAsync(userId, request);
            return Ok(new { success = result, Message = "تم تحديث الملف الشخصي بنجاح." });
        }

        [HttpPost("analyze-case/{requestId}")]
        [Authorize(Roles = "Admin,Beneficiary")] // Allowed for admins too to trigger re-analysis if needed
        public async Task<IActionResult> AnalyzeCase(int requestId)
        {
            var analysis = await _beneficiaryService.AnalyzeCaseAsync(requestId);
            return Ok(new { success = true, AIAnalysis = analysis });
        }
    }
}