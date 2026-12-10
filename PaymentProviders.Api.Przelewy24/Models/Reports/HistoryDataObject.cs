using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class HistoryDataObject
{
    /// <summary>Possible values: <c>batch</c>, <c>refund</c>, <c>transaction</c>.</summary>
    /// <seealso cref="ReportObjectType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Amount.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Currency.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Array of objects dependent on the type.</summary>
    [JsonProperty("details")]
    public List<BatchObject>? Details { get; set; }

    [JsonProperty("description")]
    public dynamic? Description { get; set; }

    [JsonProperty("enum")]
    public dynamic? Enum { get; set; }
}
