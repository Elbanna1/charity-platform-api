using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Payments;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IDonationService _donationService;

        public PaymentsController(IPaymentService paymentService, IDonationService donationService)
        {
            _paymentService = paymentService;
            _donationService = donationService;
        }

        [AllowAnonymous]
        [HttpPost("create-donation-invoice")]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateDonationInvoiceDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var email = request.DonorEmail ?? User.FindFirstValue(ClaimTypes.Email) ?? "donor@charity.com";
            var fullName = request.DonorName ?? User.FindFirstValue(ClaimTypes.Name) ?? "Donor User";
            var firstName = fullName.Split(' ')[0];
            var lastName = fullName.Contains(' ') ? fullName.Substring(fullName.IndexOf(' ') + 1) : "User";
            var phone = request.DonorPhone ?? "01000000000"; 

            // 1. Create standard pending donation
            var donationRequest = new Shared.DTOs.Donation.CreateDonationDto
            {
                CampaignId = request.CampaignId ?? 0,
                Amount = request.Amount,
                DonorName = request.DonorName,
                DonorEmail = request.DonorEmail,
                DonorPhone = request.DonorPhone,
                Message = request.Message,
                IsAnonymous = request.IsAnonymous
            };
            var donationResponse = await _donationService.CreateDonationAsync(userId, donationRequest);

            // 2. Generate Fawaterak Payment Invoice
            var result = await _paymentService.CreatePaymentInvoiceAsync(donationResponse.Id, request.Amount, email, firstName, lastName, phone);
            
            return Ok(new { success = true, message = "Invoice created successfully", data = result });
        }

        [AllowAnonymous]
        [HttpPost("webhook/success")]
        public async Task<IActionResult> WebhookSuccess([FromBody] FawaterakWebhookDto response)
        {
            await _paymentService.ProcessWebhookAsync(response);
            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("webhook/failed")]
        public async Task<IActionResult> WebhookFailed([FromBody] FawaterakWebhookDto response)
        {
            await _paymentService.ProcessWebhookAsync(response);
            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("webhook/refund")]
        public async Task<IActionResult> WebhookRefund([FromBody] FawaterakWebhookDto response)
        {
            await _paymentService.ProcessWebhookAsync(response);
            return Ok();
        }
    }

    public class CreateDonationInvoiceDto
    {
        public int? CampaignId { get; set; }
        public decimal Amount { get; set; }
        public string? Message { get; set; }
        public bool IsAnonymous { get; set; }
        public string? DonorName { get; set; }
        public string? DonorEmail { get; set; }
        public string? DonorPhone { get; set; }
    }
}