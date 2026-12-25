using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Models;

public class DataBatchDetailsObject
{
    /// <summary>Batch summary information.</summary>
    [JsonProperty("overall")]
    public OverallObject? Overall { get; set; }

    /// <summary>List of transactions.</summary>
    [JsonProperty("transactions", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Transactions { get; set; }

    /// <summary>List of refunds.</summary>
    [JsonProperty("refunds", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? Refunds { get; set; }
}
