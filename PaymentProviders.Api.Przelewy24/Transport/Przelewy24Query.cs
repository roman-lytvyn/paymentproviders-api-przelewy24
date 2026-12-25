using System.Globalization;

namespace PaymentProviders.Api.Przelewy24.Transport;

/// <summary>Collects the query parameters that have a value.</summary>
internal sealed class Przelewy24Query
{
	private Przelewy24Query(IDictionary<string, object> values) => Values = values;

	public IDictionary<string, object> Values { get; }

	public static Przelewy24Query From(IDictionary<string, object>? source) =>
		new(source == null ? new Dictionary<string, object>() : new Dictionary<string, object>(source));

	public Przelewy24Query Add(string name, string? value)
	{
		if (value != null)
			Values[name] = value;
		return this;
	}

	public Przelewy24Query Add(string name, long? value) => Add(name, value?.ToString(CultureInfo.InvariantCulture));

	public Przelewy24Query Add(string name, decimal? value) => Add(name, value?.ToString(CultureInfo.InvariantCulture));

	public Przelewy24Query Add(string name, bool? value) => Add(name, value == null ? null : value.Value ? "true" : "false");

	/// <summary>An object sent as one <c>name[key]</c> parameter for every entry.</summary>
	public Przelewy24Query AddDeep(string name, IDictionary<string, string>? entries)
	{
		if (entries != null)
			foreach (var entry in entries)
				Add($"{name}[{entry.Key}]", entry.Value);
		return this;
	}

	/// <summary>A list that repeats the parameter.</summary>
	public Przelewy24Query AddEach(string name, IEnumerable<string>? values)
	{
		var list = values?.ToArray();
		if (list is { Length: > 0 })
			Values[name] = list;
		return this;
	}

	/// <summary>A list sent as one comma separated value.</summary>
	public Przelewy24Query AddJoined(string name, IEnumerable<string>? values)
	{
		var list = values?.ToArray();
		return list is { Length: > 0 } ? Add(name, string.Join(",", list)) : this;
	}
}
