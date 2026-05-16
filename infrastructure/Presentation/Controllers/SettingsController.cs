using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Admin;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [ApiExplorerSettings(GroupName = "Settings")]
    public class SettingsController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public SettingsController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSettings([FromBody] IEnumerable<SystemSettingDto> settings)
        {
            await _adminService.UpdateSystemSettingsAsync(settings);
            return Ok(new { Message = "تم تحديث الإعدادات بنجاح" });
        }

        [HttpPut("theme")]
        public async Task<IActionResult> UpdateTheme([FromBody] ThemeSettingDto theme)
        {
            await _adminService.UpdateThemeAsync(theme);
            return Ok(new { Message = "تم تحديث سمة النظام بنجاح" });
        }
    }
}
