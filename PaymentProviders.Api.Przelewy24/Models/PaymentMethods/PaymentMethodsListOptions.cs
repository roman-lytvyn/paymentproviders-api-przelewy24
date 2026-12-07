using System.Collections.Generic;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Models;

/// <summary>Optional query parameters of <c>PaymentMethods.ListAsync</c>.</summary>
public class PaymentMethodsListOptions
{
    /// <summary>Transaction amount. This parameter lets you verify whether a given payment method is available for a specific amount.</summary>
    public long? Amount { get; set; }

    /// <summary>Currency code compliant with ISO 4217, e.g. <c>PLN</c>.</summary>
    public string? Currency { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        Przelewy24Query.From(null)
            .Add("amount", Amount)
            .Add("currency", Currency)
            .Values;
}
