using System.Collections.Generic;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Optional query parameters of <c>Reports.HistoryAsync</c>.</summary>
public class ReportsHistoryOptions
{
    /// <summary>Date in <c>YYYYMMDD</c> format.</summary>
    public string? DateFrom { get; set; }

    /// <summary>Date in <c>YYYYMMDD</c> format. The maximum range is 31 days.</summary>
    public string? DateTo { get; set; }

    /// <summary>Type of objects to load. Omit this parameter to retrieve all data. Accepted values: batch, transaction, refund.</summary>
    public string? Type { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        Przelewy24Query.From(null)
            .Add("dateFrom", DateFrom)
            .Add("dateTo", DateTo)
            .Add("type", Type)
            .Values;
}
