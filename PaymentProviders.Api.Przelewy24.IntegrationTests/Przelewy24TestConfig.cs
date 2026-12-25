using System.Text.Json;

namespace PaymentProviders.Api.Przelewy24.IntegrationTests;

/// <summary>
/// Settings of the Przelewy24 sandbox account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>P24_KEY_FILE</c> and holds the members named
/// in brackets:
/// <list type="bullet">
/// <item><c>P24_POS_ID</c> [<c>posId</c>] - the POS id of the sandbox shop.</item>
/// <item><c>P24_API_KEY</c> [<c>apiKey</c>] - the API (report) key of the sandbox shop.</item>
/// <item><c>P24_CRC</c> [<c>crc</c>] - the CRC key of the sandbox shop, used to sign requests.</item>
/// <item><c>P24_MERCHANT_ID</c> [<c>merchantId</c>] - the merchant id; the POS id when omitted.</item>
/// </list>
/// </summary>
public static class Przelewy24TestConfig
{
	public static long? PosId => long.TryParse(Read("P24_POS_ID", "posId"), out var id) && id > 0 ? id : null;

	public static string? ApiKey => Read("P24_API_KEY", "apiKey");

	public static string? Crc => Read("P24_CRC", "crc");

	public static long? MerchantId => long.TryParse(Read("P24_MERCHANT_ID", "merchantId"), out var id) && id > 0 ? id : PosId;

	public static bool IsComplete => PosId != null && ApiKey != null && Crc != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("P24_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase))
				return property.Value.ValueKind switch
				{
					JsonValueKind.String => property.Value.GetString(),
					JsonValueKind.Number => property.Value.GetRawText(),
					_ => null
				};
		return null;
	}
}
