using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Payment Service User IMPORTANT! This object is required when using the blikChargeByCode or blikChargeByAlias methods.</summary>
public class AdditionalPropertiesPSU
{
    /// <summary>IPv4 or IPv6</summary>
    [JsonProperty("IP")]
    public string? IP { get; set; }

    /// <summary><c>userAgent</c> is a string that identifies the browser and operating system.</summary>
    [JsonProperty("userAgent")]
    public string? UserAgent { get; set; }
}
