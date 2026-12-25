using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class BlikChargeByCodeResponse
{
    [JsonProperty("data")]
    public BlikChargeByCodeResponseData? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
