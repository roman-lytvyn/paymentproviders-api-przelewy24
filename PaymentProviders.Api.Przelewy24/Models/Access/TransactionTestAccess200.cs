using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionTestAccess200
{
    [JsonProperty("data")]
    public bool? Data { get; set; }

    [JsonProperty("error")]
    public string? Error { get; set; }
}
