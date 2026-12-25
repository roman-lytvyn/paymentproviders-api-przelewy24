using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionBySessionIdResponse
{
    /// <summary>Transfer title.</summary>
    [JsonProperty("statement")]
    public string? Statement { get; set; }

    /// <summary>Transaction ID.</summary>
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    /// <summary>Transaction ID assigned by the merchant.</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Transaction status: <c>0</c> - no payment; <c>1</c> - advance payment; <c>2</c> - payment made; <c>3</c> - payment returned.</summary>
    [JsonProperty("status")]
    public long? Status { get; set; }

    /// <summary>Transaction amount.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Transaction currency.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Transaction registration date.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>Payment date.</summary>
    [JsonProperty("dateOfTransaction")]
    public string? DateOfTransaction { get; set; }

    /// <summary>Customer's email.</summary>
    [JsonProperty("clientEmail")]
    public string? ClientEmail { get; set; }

    /// <summary>Customer's hashed bank account number.</summary>
    [JsonProperty("accountMD5")]
    public string? AccountMD5 { get; set; }

    /// <summary>Payment method ID.</summary>
    [JsonProperty("paymentMethod")]
    public long? PaymentMethod { get; set; }

    /// <summary>Transaction description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Customer's first name and surname.</summary>
    [JsonProperty("clientName")]
    public string? ClientName { get; set; }

    /// <summary>Customer's address.</summary>
    [JsonProperty("clientAddress")]
    public string? ClientAddress { get; set; }

    /// <summary>Customer's city.</summary>
    [JsonProperty("clientCity")]
    public string? ClientCity { get; set; }

    /// <summary>Customer's postal code.</summary>
    [JsonProperty("clientPostcode")]
    public string? ClientPostcode { get; set; }

    /// <summary>Batch number in which the transaction was settled.</summary>
    [JsonProperty("batchId")]
    public long? BatchId { get; set; }

    /// <summary>Commission.</summary>
    [JsonProperty("fee")]
    public string? Fee { get; set; }
}
