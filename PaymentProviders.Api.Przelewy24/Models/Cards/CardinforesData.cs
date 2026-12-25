using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class CardinforesData
{
    /// <summary>Unique card token (reference code)</summary>
    [JsonProperty("refId")]
    public string? RefId { get; set; }

    /// <summary>Card BIN number</summary>
    [JsonProperty("bin")]
    public long? Bin { get; set; }

    /// <summary>Masked card number.</summary>
    [JsonProperty("mask")]
    public string? Mask { get; set; }

    /// <summary>Card type (VISA, ECMC)</summary>
    [JsonProperty("cardType")]
    public string? CardType { get; set; }

    /// <summary>Expiration date in MMYYYY format</summary>
    [JsonProperty("cardDate")]
    public string? CardDate { get; set; }

    /// <summary>Unique card hash - different for each card.</summary>
    [JsonProperty("hash")]
    public string? Hash { get; set; }
}
