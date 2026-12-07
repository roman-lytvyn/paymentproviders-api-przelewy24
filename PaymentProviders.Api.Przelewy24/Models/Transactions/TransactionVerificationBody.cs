using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionVerificationBody
{
    /// <summary>Store ID (merchant ID by default)</summary>
    [JsonProperty("merchantId")]
    public long? MerchantId { get; set; }

    /// <summary>Store ID (merchant ID by default)</summary>
    [JsonProperty("posId")]
    public long? PosId { get; set; }

    /// <summary>Unique identifier from the merchant's system</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Transaction amount expressed in grosz, e.g. <c>1.23 PLN = 123</c>.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Currency.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Transaction ID assigned by Przelewy24</summary>
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    /// <summary>Parameter checksum: {"sessionId":"str","orderId":int,"amount":int,"currency":"str","crc":"str"} Calculated using the SHA-384 algorithm IMPORTANT! When using the <c>json_encode</c> function, apply the following flags: "JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES"</summary>
    [JsonProperty("sign")]
    public string? Sign { get; set; }
}
