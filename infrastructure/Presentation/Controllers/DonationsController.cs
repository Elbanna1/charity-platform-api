using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Donation;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationsController : ControllerBase
    {
        private readonly IDonationService _donationService;

        public DonationsController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Donate([FromBody] CreateDonationDto request)
        {
            var donorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _donationService.CreateDonationAsync(donorId, request);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyHistory()
        {
            var donorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var history = await _donationService.GetDonorHistoryAsync(donorId);
            return Ok(history);
        }

        [HttpGet("campaign/{campaignId}")]
        public async Task<IActionResult> GetCampaignDonations(int campaignId)
        {
            var donations = await _donationService.GetCampaignDonationsAsync(campaignId);
            return Ok(donations);
        }
    }
}