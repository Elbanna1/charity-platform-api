using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GamificationController : ControllerBase
    {
        private readonly IGamificationService _gamificationService;

        public GamificationController(IGamificationService gamificationService)
        {
            _gamificationService = gamificationService;
        }

        [HttpGet("my-stats")]
        public async Task<IActionResult> GetMyStats()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var stats = await _gamificationService.GetUserStatsAsync(userId);
            return Ok(stats);
        }

        [HttpGet("my-badges")]
        public async Task<IActionResult> GetMyBadges()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var badges = await _gamificationService.GetMyBadgesAsync(userId);
            return Ok(badges);
        }

        [AllowAnonymous]
        [HttpGet("leaderboard")]
        public async Task<IActionResult> GetLeaderboard([FromQuery] int top = 10)
        {
            var leaderboard = await _gamificationService.GetLeaderboardAsync(top);
            return Ok(leaderboard);
        }
    }
}