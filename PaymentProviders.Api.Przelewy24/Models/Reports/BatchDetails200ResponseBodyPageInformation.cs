using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Pagination information.</summary>
public class BatchDetails200ResponseBodyPageInformation
{
    /// <summary>Number of records on the current page.</summary>
    [JsonProperty("recordsOnPage")]
    public long? RecordsOnPage { get; set; }

    /// <summary>Total number of records.</summary>
    [JsonProperty("recordsAll")]
    public long? RecordsAll { get; set; }

    /// <summary>Number of pages.</summary>
    [JsonProperty("pageCount")]
    public long? PageCount { get; set; }
}
