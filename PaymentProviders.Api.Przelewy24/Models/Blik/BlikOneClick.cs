using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class BlikOneClick
{
    /// <summary>Token obtained when registering the transaction using the transaction/register request. IMPORTANT! To charge the payer correctly using blikChargeByAlias, include the PSU object inside the additional object in the transaction/register request.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Note! Sending this parameter will overwrite the existing alias. A unique user alias that can be used to charge funds during subsequent transactions. IMPORTANT! This parameter is required if the request contains the <c>recurring</c> object.</summary>
    [JsonProperty("aliasValue")]
    public string? AliasValue { get; set; }

    /// <summary>Note! Sending this parameter will overwrite the existing label. Alias label displayed in the application. IMPORTANT! This parameter is required if the request contains the <c>recurring</c> object.</summary>
    [JsonProperty("aliasLabel")]
    public string? AliasLabel { get; set; }

    /// <summary>Object containing information about a recurring BLIK payment. Recurring payment functionality is not enabled by default. To activate the service, contact Technical Support using the contact form.</summary>
    [JsonProperty("recurring")]
    public RecurringParamsIn? Recurring { get; set; }
}
