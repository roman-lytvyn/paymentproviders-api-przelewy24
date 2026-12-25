using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class HistoryResponse200Body
{
    /// <summary>Array of batch, transaction, and refund objects.</summary>
    [JsonProperty("data")]
    public List<HistoryDataObject>? Data { get; set; }

    /// <summary>Token required to retrieve the next page.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary><c>0</c> if the response is correct.</summary>
    [JsonProperty("responseCode")]
    public long? ResponseCode { get; set; }

    /// <summary>Pagination information.</summary>
    [JsonProperty("pageInformation")]
    public List<PageInformationObject>? PageInformation { get; set; }
}
