using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [ApiExplorerSettings(GroupName = "Notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public NotificationsController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("emergency-alert")]
        public async Task<IActionResult> SendEmergencyAlert([FromBody] string message)
        {
            await _adminService.SendEmergencyAlertAsync(message);
            return Ok(new { Message = "تم إرسال تنبيه الطوارئ بنجاح" });
        }
    }
}
