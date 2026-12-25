namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Optional query parameters of <c>Reports.HistoryAsync</c>.</summary>
public class ReportsHistoryOptions
{
    /// <summary>Date in <c>YYYYMMDD</c> format.</summary>
    public string? DateFrom { get; set; }

    /// <summary>Date in <c>YYYYMMDD</c> format. The maximum range is 31 days.</summary>
    public string? DateTo { get; set; }

    /// <summary>Type of objects to load. Omit this parameter to retrieve all data. Accepted values: batch, transaction, refund.</summary>
    /// <seealso cref="ReportObjectType"/>
    public string? Type { get; set; }
}
