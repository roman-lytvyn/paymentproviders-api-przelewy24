using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class BatchDetails200ResponseBody
{
    /// <summary>Token required to request the next page.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>0 if the response is correct.</summary>
    [JsonProperty("responseCode")]
    public long? ResponseCode { get; set; }

    /// <summary>Pagination information.</summary>
    [JsonProperty("pageInformation")]
    public BatchDetails200ResponseBodyPageInformation? PageInformation { get; set; }

    /// <summary>Array of transactions, refunds, and batches.</summary>
    [JsonProperty("data")]
    public List<DataBatchDetailsObject>? Data { get; set; }
}
