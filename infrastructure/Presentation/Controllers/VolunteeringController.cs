using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Volunteering;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VolunteeringController : ControllerBase
    {
        private readonly IVolunteeringService _volunteeringService;

        public VolunteeringController(IVolunteeringService volunteeringService)
        {
            _volunteeringService = volunteeringService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var opportunities = await _volunteeringService.GetAllOpportunitiesAsync();
            return Ok(opportunities);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var opportunity = await _volunteeringService.GetOpportunityByIdAsync(id);
            return Ok(opportunity);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateOpportunityDto request)
        {
            var result = await _volunteeringService.CreateOpportunityAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateOpportunityDto request)
        {
            await _volunteeringService.UpdateOpportunityAsync(id, request);
            return Ok(new { message = "تم تحديث فرصة التطوع بنجاح" });
        }

        [HttpPost("{id}/apply")]
        public async Task<IActionResult> Apply(int id)
        {
            var volunteerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _volunteeringService.ApplyForOpportunityAsync(volunteerId, id);
            return Ok(new { message = "تم التقديم على فرصة التطوع بنجاح" });
        }

        [HttpDelete("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var volunteerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _volunteeringService.CancelApplicationAsync(volunteerId, id);
            return Ok(new { message = "تم إلغاء طلب التطوع بنجاح" });
        }

        [HttpGet("certificates")]
        public async Task<IActionResult> GetMyCertificates()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var certificates = await _volunteeringService.GetMyCertificatesAsync(userId);
            return Ok(certificates);
        }

        [HttpGet("my-applications")]
        public async Task<IActionResult> GetMyApplications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var apps = await _volunteeringService.GetMyApplicationsAsync(userId);
            return Ok(apps);
        }

        [HttpGet("hours-tracker")]
        public async Task<IActionResult> GetHoursTracker()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var tracker = await _volunteeringService.GetMyHoursTrackerAsync(userId);
            return Ok(tracker);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("top-volunteers")]
        public async Task<IActionResult> GetTopVolunteers([FromQuery] int top = 10)
        {
            var data = await _volunteeringService.GetTopVolunteersAsync(top);
            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("grant-certificate")]
        public async Task<IActionResult> GrantCertificate([FromBody] GrantCertificateDto request)
        {
            var cert = await _volunteeringService.GrantCertificateAsync(request);
            return Ok(new { success = true, message = "تم منح الشهادة بنجاح", data = cert });
        }
    }
}