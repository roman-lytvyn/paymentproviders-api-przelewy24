using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class Cardinfores
{
    [JsonProperty("data")]
    public CardinforesData? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
