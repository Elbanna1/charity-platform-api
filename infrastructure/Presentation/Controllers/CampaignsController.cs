using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Campaign;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService _campaignService;

        public CampaignsController(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _campaignService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => Ok(await _campaignService.GetByIdAsync(id));

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query) => Ok(await _campaignService.SearchAsync(query));

        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(int id) => Ok(await _campaignService.GetCommentsAsync(id));

        [HttpGet("{id}/donation-history")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDonationHistory(int id) => Ok(await _campaignService.GetDonationsAsync(id));

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] CreateCampaignDto request)
        {
            var campaign = await _campaignService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = campaign.Id }, campaign);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateCampaignDto request)
        {
            await _campaignService.UpdateAsync(id, request);
            return Ok(new { Message = "Campaign updated successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _campaignService.DeleteAsync(id);
            return Ok(new { Message = "Campaign deleted successfully" });
        }

        [HttpPost("{id}/upload-cover")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UploadCover(int id, IFormFile file)
        {
            var url = await _campaignService.UploadCoverAsync(id, file);
            return Ok(new { Url = url });
        }

        [HttpPost("{id}/comments")]
        [Authorize]
        public async Task<IActionResult> AddComment(int id, [FromBody] CreateCampaignCommentDto request)
        {
            var comment = await _campaignService.AddCommentAsync(id, GetUserId(), request);
            return Ok(comment);
        }

        [HttpPost("{id}/donate")]
        [Authorize]
        public async Task<IActionResult> Donate(int id, [FromQuery] decimal amount, [FromQuery] string paymentMethod)
        {
            var result = await _campaignService.DonateAsync(id, GetUserId(), amount, paymentMethod);
            return Ok(result);
        }
    }
}