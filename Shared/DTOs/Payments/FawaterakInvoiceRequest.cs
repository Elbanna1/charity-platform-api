using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Shared.DTOs.Payments
{
    public class FawaterakInvoiceRequest
    {
        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; } = 2; // 2 for Visa/Mastercard usually, 3 for Fawry, etc. Can be dynamic.

        [JsonPropertyName("cartTotal")]
        public string CartTotal { get; set; } = string.Empty;

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "EGP";

        [JsonPropertyName("customer")]
        public FawaterakCustomer Customer { get; set; } = new();

        [JsonPropertyName("redirectionUrls")]
        public FawaterakRedirectionUrls RedirectionUrls { get; set; } = new();

        [JsonPropertyName("cartItems")]
        public List<FawaterakCartItem> CartItems { get; set; } = new();
    }

    public class FawaterakCustomer
    {
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("phone")]
        public string Phone { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string Address { get; set; } = "Egypt";
    }

    public class FawaterakRedirectionUrls
    {
        [JsonPropertyName("successUrl")]
        public string SuccessUrl { get; set; } = string.Empty;

        [JsonPropertyName("failUrl")]
        public string FailUrl { get; set; } = string.Empty;
        
        [JsonPropertyName("pendingUrl")]
        public string PendingUrl { get; set; } = string.Empty;
    }

    public class FawaterakCartItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public string Price { get; set; } = string.Empty;

        [JsonPropertyName("quantity")]
        public string Quantity { get; set; } = "1";
    }

    public class FawaterakInvoiceResponse
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public FawaterakInvoiceResponseData? Data { get; set; }
    }

    public class FawaterakInvoiceResponseData
    {
        [JsonPropertyName("invoice_id")]
        public int InvoiceId { get; set; }

        [JsonPropertyName("invoice_key")]
        public string InvoiceKey { get; set; } = string.Empty;

        [JsonPropertyName("payment_data")]
        public FawaterakPaymentData? PaymentData { get; set; }
    }

    public class FawaterakPaymentData
    {
        [JsonPropertyName("redirectTo")]
        public string RedirectTo { get; set; } = string.Empty;
    }
}
