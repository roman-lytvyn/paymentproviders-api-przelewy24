using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionVerificationResponseData
{
    [JsonProperty("status")]
    public string? Status { get; set; }
}
