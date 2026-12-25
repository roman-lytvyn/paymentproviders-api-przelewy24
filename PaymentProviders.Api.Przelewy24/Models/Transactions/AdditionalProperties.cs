using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class AdditionalProperties
{
    /// <summary>Additional delivery data</summary>
    [JsonProperty("shipping")]
    public AdditionalPropertiesShipping? Shipping { get; set; }

    /// <summary>Payment Service User IMPORTANT! This object is required when using the blikChargeByCode or blikChargeByAlias methods.</summary>
    [JsonProperty("PSU")]
    public AdditionalPropertiesPSU? PSU { get; set; }
}
