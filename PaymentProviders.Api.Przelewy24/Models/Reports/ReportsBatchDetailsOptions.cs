using System.Collections.Generic;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Optional query parameters of <c>Reports.BatchDetailsAsync</c>.</summary>
public class ReportsBatchDetailsOptions
{
    /// <summary>Unique batch identifier.</summary>
    public long? Batch { get; set; }

    /// <summary>Token required to retrieve the next page.</summary>
    public string? Token { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        Przelewy24Query.From(null)
            .Add("batch", Batch)
            .Add("token", Token)
            .Values;
}
