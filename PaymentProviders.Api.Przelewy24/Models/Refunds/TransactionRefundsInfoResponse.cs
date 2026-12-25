using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRefundsInfoResponse
{
    [JsonProperty("data")]
    public TransactionWithRefundsResponse? Data { get; set; }

    [JsonProperty("responseCode")]
    public decimal? ResponseCode { get; set; }
}
