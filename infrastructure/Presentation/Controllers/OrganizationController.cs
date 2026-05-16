using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Beneficiary;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    // Organizations submit campaign requests and view their own request history.
    // Functionally they reuse the same SupportRequest entity + service that
    // beneficiaries use — only the controller (and its role guard) is separate
    // so each actor lands on its own routes / pages.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Organization")]
    public class OrganizationController : ControllerBase
    {
        private readonly IBeneficiaryService _beneficiaryService;

        public OrganizationController(IBeneficiaryService beneficiaryService)
        {
            _beneficiaryService = beneficiaryService;
        }

        private string CurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("apply")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Apply([FromForm] ApplySupportDto request)
        {
            var result = await _beneficiaryService.ApplyForSupportAsync(CurrentUserId(), request);
            return Ok(new { Message = "تم تقديم طلب الحملة بنجاح وهو قيد المراجعة.", Data = result });
        }

        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var requests = await _beneficiaryService.GetMyRequestsAsync(CurrentUserId());
            return Ok(requests);
        }

        [HttpGet("requests/{id}")]
        public async Task<IActionResult> GetRequest(int id)
        {
            var request = await _beneficiaryService.GetRequestByIdAsync(CurrentUserId(), id);
            return Ok(request);
        }

        [HttpPut("requests/{id}")]
        public async Task<IActionResult> UpdateRequest(int id, [FromBody] UpdateSupportRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ok = await _beneficiaryService.UpdateRequestAsync(CurrentUserId(), id, request);
            return Ok(new { success = ok, Message = "تم تحديث الطلب بنجاح." });
        }

        [HttpPut("requests/{id}/acknowledge")]
        public async Task<IActionResult> Acknowledge(int id)
        {
            var ok = await _beneficiaryService.AcknowledgeMoreInfoAsync(CurrentUserId(), id);
            return Ok(new { success = ok, Message = "تم تأكيد الإطلاع." });
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var dashboard = await _beneficiaryService.GetDashboardAsync(CurrentUserId());
            return Ok(dashboard);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _beneficiaryService.GetProfileAsync(CurrentUserId());
            return Ok(profile);
        }
    }
}
