using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class ChargeCard3dsSuccessResponse
{
    [JsonProperty("data")]
    public ChargeCard3dsSuccessResponseData? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
