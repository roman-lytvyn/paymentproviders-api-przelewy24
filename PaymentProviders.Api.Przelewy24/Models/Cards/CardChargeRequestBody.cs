using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class CardChargeRequestBody
{
    /// <summary>Token registered using the transaction/register method. The card reference number must be provided during registration in the methodRefId parameter.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
