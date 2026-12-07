using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRefund201Item
{
    /// <summary>ID of the refunded transaction assigned by Przelewy24</summary>
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    /// <summary>Transaction session ID in the partner's system.</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Refund amount</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Transaction description</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Was the refund attempt successful?</summary>
    [JsonProperty("status")]
    public bool? Status { get; set; }

    /// <summary>Text description of a successfully completed refund.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
