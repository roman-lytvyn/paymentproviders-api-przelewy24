using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class BlikChargeByCodeResponseData
{
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}
