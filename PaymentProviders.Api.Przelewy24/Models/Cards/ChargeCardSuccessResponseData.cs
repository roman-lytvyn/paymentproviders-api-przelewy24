using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class ChargeCardSuccessResponseData
{
    /// <summary>Registered transaction ID</summary>
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }
}
