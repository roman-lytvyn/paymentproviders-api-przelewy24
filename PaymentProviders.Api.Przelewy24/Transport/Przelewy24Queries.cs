using PaymentProviders.Api.Przelewy24.Models;

namespace PaymentProviders.Api.Przelewy24.Transport;

/// <summary>Turns the option objects of the list operations into query parameters.</summary>
internal static class Przelewy24Queries
{
	public static IDictionary<string, object> From(PaymentMethodsListOptions? options) =>
		Przelewy24Query.From(null)
			.Add("amount", options?.Amount)
			.Add("currency", options?.Currency)
			.Values;

	public static IDictionary<string, object> From(ReportsHistoryOptions? options) =>
		Przelewy24Query.From(null)
			.Add("dateFrom", options?.DateFrom)
			.Add("dateTo", options?.DateTo)
			.Add("type", options?.Type)
			.Values;

	public static IDictionary<string, object> From(ReportsBatchDetailsOptions? options) =>
		Przelewy24Query.From(null)
			.Add("batch", options?.Batch)
			.Add("token", options?.Token)
			.Values;
}
