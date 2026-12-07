using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class CardPaySuccessResponseData
{
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    [JsonProperty("redirectUrl")]
    public string? RedirectUrl { get; set; }
}
