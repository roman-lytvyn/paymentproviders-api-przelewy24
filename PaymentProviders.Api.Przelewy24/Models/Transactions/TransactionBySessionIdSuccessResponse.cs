using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionBySessionIdSuccessResponse
{
    [JsonProperty("data")]
    public TransactionBySessionIdResponse? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
