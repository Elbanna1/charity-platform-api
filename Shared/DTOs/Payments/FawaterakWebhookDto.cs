using System.Text.Json.Serialization;

namespace Shared.DTOs.Payments
{
    public class FawaterakWebhookDto
    {
        [JsonPropertyName("invoice_id")]
        public int InvoiceId { get; set; }

        [JsonPropertyName("invoice_key")]
        public string InvoiceKey { get; set; } = string.Empty;

        [JsonPropertyName("invoice_status")]
        public string InvoiceStatus { get; set; } = string.Empty; // e.g., "paid", "failed", "refunded", "canceled"

        [JsonPropertyName("invoice_reference")]
        public string InvoiceReference { get; set; } = string.Empty;
    }

    public class PaymentResponseDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceKey { get; set; } = string.Empty;
        public string InvoiceStatus { get; set; } = "Pending";
        public string InvoiceReference { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
        public string IframeUrl { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int CampaignId { get; set; }
    }
}
