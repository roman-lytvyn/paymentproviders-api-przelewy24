using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionVerificationResponse
{
    [JsonProperty("data")]
    public TransactionVerificationResponseData? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
