using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRegistrationOffline200Data
{
    /// <summary>Unique transaction ID assigned by P24.</summary>
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    /// <summary>Unique ID assigned by the merchant's system.</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Transaction amount.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Full payment title.</summary>
    [JsonProperty("statement")]
    public string? Statement { get; set; }

    /// <summary>Account number for payment.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Name of the payment recipient.</summary>
    [JsonProperty("ibanOwner")]
    public string? IbanOwner { get; set; }

    /// <summary>Address of the payment recipient.</summary>
    [JsonProperty("ibanOwnerAddress")]
    public string? IbanOwnerAddress { get; set; }
}
