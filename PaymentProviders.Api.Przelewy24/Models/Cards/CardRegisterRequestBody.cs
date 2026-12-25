using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class CardRegisterRequestBody
{
    /// <summary>Token obtained during registration</summary>
    [JsonProperty("transactionToken")]
    public string? TransactionToken { get; set; }

    /// <summary>Card number</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    /// <summary>Expiration date in MMYYYY format</summary>
    [JsonProperty("cardDate")]
    public string? CardDate { get; set; }

    /// <summary>Card CVV</summary>
    [JsonProperty("cvv")]
    public string? Cvv { get; set; }

    /// <summary>Cardholder's full name</summary>
    [JsonProperty("clientName")]
    public string? ClientName { get; set; }
}
