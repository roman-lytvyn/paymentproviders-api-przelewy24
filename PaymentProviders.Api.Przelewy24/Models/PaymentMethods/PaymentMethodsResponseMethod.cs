using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class PaymentMethodsResponseMethod
{
    /// <summary>Payment method name</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Payment method identifier</summary>
    [JsonProperty("id")]
    public long? Id { get; set; }

    /// <summary>Payment method.</summary>
    /// <seealso cref="PaymentMethodsResponseMethodGroup"/>
    [JsonProperty("group")]
    public string? Group { get; set; }

    /// <summary>Payment method.</summary>
    /// <seealso cref="PaymentMethodsResponseMethodSubgroup"/>
    [JsonProperty("subgroup")]
    public string? Subgroup { get; set; }

    /// <summary>Status indicating whether the method is active.</summary>
    [JsonProperty("status")]
    public bool? Status { get; set; }

    /// <summary>Image URL</summary>
    [JsonProperty("imgUrl")]
    public string? ImgUrl { get; set; }

    /// <summary>Mobile image URL</summary>
    [JsonProperty("mobileImgUrl")]
    public string? MobileImgUrl { get; set; }

    /// <summary>Specifies whether the payment method is available on mobile devices.</summary>
    [JsonProperty("mobile")]
    public bool? Mobile { get; set; }

    /// <summary>Object containing information about the method's availability hours. Methods with IDs <c>177</c> and <c>178</c> return the Boolean value <c>true</c> or <c>false</c>.</summary>
    [JsonProperty("availabilityHours")]
    public AvailabilityHours? AvailabilityHours { get; set; }
}
