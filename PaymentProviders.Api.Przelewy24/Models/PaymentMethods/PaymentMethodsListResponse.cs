using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class PaymentMethodsListResponse
{
    /// <summary>List of methods</summary>
    [JsonProperty("data")]
    public List<PaymentMethodsResponseMethod>? Data { get; set; }

    /// <summary>List of agreements</summary>
    [JsonProperty("agreements")]
    public List<dynamic>? Agreements { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }
}
