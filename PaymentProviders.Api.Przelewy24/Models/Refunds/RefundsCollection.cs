using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class RefundsCollection
{
    [JsonProperty("batchId")]
    public long? BatchId { get; set; }

    [JsonProperty("requestId")]
    public string? RequestId { get; set; }

    [JsonProperty("date")]
    public string? Date { get; set; }

    [JsonProperty("login")]
    public string? Login { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Refund status: <c>1</c> - completed; <c>2</c> - pending execution; <c>3</c> - awaiting P24 approval; <c>4</c> - rejected.</summary>
    [JsonProperty("status")]
    public long? Status { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
