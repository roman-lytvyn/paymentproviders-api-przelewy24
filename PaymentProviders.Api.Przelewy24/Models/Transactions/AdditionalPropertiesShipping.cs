using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Additional delivery data</summary>
public class AdditionalPropertiesShipping
{
    /// <summary>Delivery type: <c>0</c> - courier; <c>1</c> - delivery to a pickup point; <c>2</c> - parcel locker; <c>3</c> - in-store pickup.</summary>
    [JsonProperty("type")]
    public long? Type { get; set; }

    /// <summary>Delivery address: street and number</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>Postal code</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }

    /// <summary>Shipping-address city</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Shipping-address country</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }
}
