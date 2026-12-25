using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRegistrationOffline200
{
    [JsonProperty("data")]
    public TransactionRegistrationOffline200Data? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
