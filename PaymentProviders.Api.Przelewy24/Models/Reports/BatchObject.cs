using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class BatchObject
{
    /// <summary>Batch creation date. Format: <c>YYYY-MM-DD HH:MM:SS</c>.</summary>
    [JsonProperty("dateIn")]
    public string? DateIn { get; set; }

    /// <summary>Batch payout date. Format: <c>YYYY-MM-DD HH:MM:SS</c>.</summary>
    [JsonProperty("dateOut")]
    public string? DateOut { get; set; }

    /// <summary>Unique batch ID.</summary>
    [JsonProperty("batchId")]
    public long? BatchId { get; set; }

    /// <summary>Total commission.</summary>
    [JsonProperty("commision")]
    public long? Commision { get; set; }

    /// <summary>Fee.</summary>
    [JsonProperty("charge")]
    public long? Charge { get; set; }

    /// <summary>Total refunds.</summary>
    [JsonProperty("refund")]
    public long? Refund { get; set; }
}
