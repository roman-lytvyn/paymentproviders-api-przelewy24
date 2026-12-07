using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class DataBatchDetailsObject
{
    /// <summary>Batch summary information.</summary>
    [JsonProperty("overall")]
    public OverallObject? Overall { get; set; }

    /// <summary>List of transactions.</summary>
    [JsonProperty("transactions")]
    public List<dynamic>? Transactions { get; set; }

    /// <summary>List of refunds.</summary>
    [JsonProperty("refunds")]
    public List<dynamic>? Refunds { get; set; }
}
