using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Object containing information about a recurring BLIK payment. Recurring payment functionality is not enabled by default. To activate the service, contact Technical Support using the contact form.</summary>
public class RecurringParamsIn
{
    /// <summary>Recurring payment type. Allowed values: <c>A</c>, <c>M</c>, <c>O</c>.</summary>
    /// <seealso cref="RecurringParamsInType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Recurring payment expiration date in <c>YYYY-MM-DDThh:mm:ss</c> format.</summary>
    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }

    /// <summary>Payment frequency. The value must match the regular expression: <c>[1-9][0-9]{0,2}[DWMY]</c>.</summary>
    [JsonProperty("frequency")]
    public string? Frequency { get; set; }

    /// <summary>Maximum total amount that may be charged during the entire process.</summary>
    [JsonProperty("totalLimitAmount")]
    public long? TotalLimitAmount { get; set; }

    /// <summary>Maximum amount of a single charge.</summary>
    [JsonProperty("limitAmount")]
    public long? LimitAmount { get; set; }

    /// <summary>Number of payments to be made during the entire process.</summary>
    [JsonProperty("totalLimitCount")]
    public long? TotalLimitCount { get; set; }

    /// <summary>Parameter indicating whether the bank's support for recurring payments has been checked. A value of <c>false</c> means that no such verification was performed.</summary>
    [JsonProperty("availableBanks")]
    public bool? AvailableBanks { get; set; }
}
