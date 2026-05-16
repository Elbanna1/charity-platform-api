using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Service.Abstraction;
using Shared.DTOs.Payments;
using Shared.DTOs.Settings;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class FawaterakService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly FawaterakSettings _settings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FawaterakService> _logger;

        public FawaterakService(
            HttpClient httpClient,
            IOptions<FawaterakSettings> settings,
            IUnitOfWork unitOfWork,
            ILogger<FawaterakService> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _unitOfWork = unitOfWork;
            _logger = logger;
            
            _httpClient.BaseAddress = new System.Uri(_settings.BaseUrl.TrimEnd('/') + "/");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<PaymentResponseDto?> CreatePaymentInvoiceAsync(int donationId, decimal amount, string email, string firstName, string lastName, string phone)
        {
            var request = new FawaterakInvoiceRequest
            {
                PaymentMethodId = 2, // Standard Credit Card
                CartTotal = amount.ToString("0.00"),
                Currency = "EGP",
                Customer = new FawaterakCustomer
                {
                    FirstName = string.IsNullOrWhiteSpace(firstName) ? "Donor" : firstName,
                    LastName = string.IsNullOrWhiteSpace(lastName) ? "User" : lastName,
                    Email = string.IsNullOrWhiteSpace(email) ? "donor@charity.local" : email,
                    Phone = string.IsNullOrWhiteSpace(phone) ? "01000000000" : phone
                },
                RedirectionUrls = new FawaterakRedirectionUrls
                {
                    SuccessUrl = _settings.SuccessUrl,
                    FailUrl = _settings.FailUrl,
                    PendingUrl = _settings.SuccessUrl
                },
                CartItems = new System.Collections.Generic.List<FawaterakCartItem>
                {
                    new FawaterakCartItem
                    {
                        Name = $"Donation #{donationId}",
                        Price = amount.ToString("0.00"),
                        Quantity = "1"
                    }
                }
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Fawaterak endpoint to initialize payment
            var response = await _httpClient.PostAsync("invoiceInitPay", content);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                _logger.LogError("Fawaterak API Error: {err}", err);
                throw new BadRequestException("Failed to generate payment invoice. Please try again.");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<FawaterakInvoiceResponse>(responseBody);

            if (result?.Data?.PaymentData?.RedirectTo == null)
            {
                _logger.LogError("Fawaterak response did not contain RedirectTo URL.");
                throw new BadRequestException("Invalid payment gateway response.");
            }

            var donation = await _unitOfWork.Repository<Donation, int>().GetByIdAsync(donationId);
            if (donation != null)
            {
                donation.TransactionId = result.Data.InvoiceId.ToString();
                _unitOfWork.Repository<Donation, int>().Update(donation);
                await _unitOfWork.CompleteAsync();
            }

            return new PaymentResponseDto
            {
                InvoiceId = result.Data.InvoiceId,
                InvoiceKey = result.Data.InvoiceKey,
                InvoiceStatus = "Pending",
                InvoiceReference = donationId.ToString(),
                PaymentUrl = result.Data.PaymentData.RedirectTo,
                IframeUrl = result.Data.PaymentData.RedirectTo,
                Amount = amount,
                CampaignId = donation?.CampaignId ?? 0
            };
        }

        public async Task<bool> ProcessWebhookAsync(FawaterakWebhookDto webhookData)
        {
            var donation = await _unitOfWork.Repository<Donation, int>().GetTable()
                .Include(d => d.Campaign)
                .FirstOrDefaultAsync(d => d.TransactionId == webhookData.InvoiceId.ToString());

            if (donation == null)
            {
                _logger.LogWarning("Webhook received for unknown invoice {InvoiceId}", webhookData.InvoiceId);
                return false;
            }

            var status = webhookData.InvoiceStatus.ToLower();

            if (status == "paid")
            {
                if (donation.Status != "Success")
                {
                    donation.Status = "Success";
                    
                    if (donation.Campaign != null)
                    {
                        donation.Campaign.RaisedAmount += donation.Amount;
                        _unitOfWork.Repository<Campaign, int>().Update(donation.Campaign);
                    }
                }
            }
            else if (status == "failed" || status == "canceled")
            {
                donation.Status = "Failed";
            }
            else if (status == "refunded")
            {
                donation.Status = "Refunded";
                if (donation.Campaign != null)
                {
                    donation.Campaign.RaisedAmount -= donation.Amount;
                    if (donation.Campaign.RaisedAmount < 0) donation.Campaign.RaisedAmount = 0;
                    _unitOfWork.Repository<Campaign, int>().Update(donation.Campaign);
                }
            }

            _unitOfWork.Repository<Donation, int>().Update(donation);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
