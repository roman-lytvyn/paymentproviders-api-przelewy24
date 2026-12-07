using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class CardPaySuccessResponse
{
    [JsonProperty("data")]
    public CardPaySuccessResponseData? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
