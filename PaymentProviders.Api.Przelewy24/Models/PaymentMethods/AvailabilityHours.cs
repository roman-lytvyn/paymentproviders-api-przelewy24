using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Object containing information about the method's availability hours. Methods with IDs <c>177</c> and <c>178</c> return the Boolean value <c>true</c> or <c>false</c>.</summary>
public class AvailabilityHours
{
    [JsonProperty("mondayToFriday")]
    public string? MondayToFriday { get; set; }

    [JsonProperty("saturday")]
    public string? Saturday { get; set; }

    [JsonProperty("sunday")]
    public string? Sunday { get; set; }
}
