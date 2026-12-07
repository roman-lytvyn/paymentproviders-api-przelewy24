using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRegistrationResponseData
{
    [JsonProperty("token")]
    public string? Token { get; set; }
}
