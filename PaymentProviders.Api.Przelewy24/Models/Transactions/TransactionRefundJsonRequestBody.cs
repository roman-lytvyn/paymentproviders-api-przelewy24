using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRefundJsonRequestBody
{
    /// <summary>Unique request identifier.</summary>
    [JsonProperty("requestId")]
    public string? RequestId { get; set; }

    [JsonProperty("refunds")]
    public List<RefundRequestArrayDataBasic>? Refunds { get; set; }

    /// <summary>Unique identifier of a valid refund request in the merchant's system.</summary>
    [JsonProperty("refundsUuid")]
    public string? RefundsUuid { get; set; }

    /// <summary>URL to which refund data is sent</summary>
    [JsonProperty("urlStatus")]
    public string? UrlStatus { get; set; }
}
