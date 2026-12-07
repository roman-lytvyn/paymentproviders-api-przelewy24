using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class Transaction200Blik
{
    /// <summary>Array of objects associated with a BLIK alias</summary>
    [JsonProperty("data")]
    public List<BlikAlias200>? Data { get; set; }

    /// <summary>Response code</summary>
    [JsonProperty("responseCode")]
    public long? ResponseCode { get; set; }
}
