using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionWithRefundsResponse
{
    [JsonProperty("orderId")]
    public long? OrderId { get; set; }

    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("refunds")]
    public List<RefundsCollection>? Refunds { get; set; }
}
