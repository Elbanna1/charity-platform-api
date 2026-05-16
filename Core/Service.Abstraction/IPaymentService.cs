using Shared.DTOs.Payments;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto?> CreatePaymentInvoiceAsync(int donationId, decimal amount, string email, string firstName, string lastName, string phone);
        Task<bool> ProcessWebhookAsync(FawaterakWebhookDto webhookData);
    }
}