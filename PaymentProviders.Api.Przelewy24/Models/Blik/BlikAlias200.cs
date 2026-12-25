using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class BlikAlias200
{
    /// <summary>Alias value</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Alias type</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Alias status</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Alias expiration date</summary>
    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }
}
