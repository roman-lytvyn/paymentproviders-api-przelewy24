using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Przelewy24.Transport;

internal sealed partial class Przelewy24Transport
{
	public IDictionary<string, string> Headers(Przelewy24RequestOptions? requestOptions) => new Dictionary<string, string>();

	static partial void Annotate(Przelewy24Response response, HttpResponseHeaders headers)
	{
	}

	// { "error": "...", "code": "..." }
	private static Przelewy24Error ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is JObject json)
		{
			var result = new Przelewy24Error { Code = Value(json, "code"), Message = Value(json, "error") };
			if (result.Code != null || result.Message != null)
				return result;
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static string? Value(JToken? json, string name) =>
		json?[name] is { Type: JTokenType.String or JTokenType.Integer } token ? token.ToString() : null;

	private static Przelewy24Error Unreadable(string message) => new() { Text = message };
}
