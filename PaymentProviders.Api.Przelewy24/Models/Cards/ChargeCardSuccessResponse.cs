using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class ChargeCardSuccessResponse
{
    [JsonProperty("data")]
    public ChargeCardSuccessResponseData? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
