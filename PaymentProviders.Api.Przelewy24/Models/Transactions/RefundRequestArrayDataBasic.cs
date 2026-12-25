using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class RefundRequestArrayDataBasic
{
    /// <summary>ID of the refunded transaction assigned by Przelewy24</summary>
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    /// <summary>Session ID of the refunded transaction in the partner's system.</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Refund amount</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Refund description shown in the bank transfer title</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
