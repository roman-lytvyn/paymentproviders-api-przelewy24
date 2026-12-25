using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRegisterOfflineRequest
{
    [JsonProperty("token")]
    public string? Token { get; set; }
}
