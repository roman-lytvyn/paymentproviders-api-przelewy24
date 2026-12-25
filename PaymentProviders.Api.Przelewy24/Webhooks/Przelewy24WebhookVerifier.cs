using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Przelewy24.Signing;

namespace PaymentProviders.Api.Przelewy24.Webhooks;

/// <summary>
/// Checks that a notification comes from Przelewy24. The notification body is JSON and carries a <c>sign</c> field,
/// which must equal the SHA-384 hash of the listed fields together with the <c>crc</c> key of the shop.
/// </summary>
public class Przelewy24WebhookVerifier
{
	private readonly string _crc;

	/// <param name="crc">The CRC key of the shop from the Przelewy24 panel.</param>
	public Przelewy24WebhookVerifier(string crc)
	{
		if (string.IsNullOrWhiteSpace(crc))
			throw new ArgumentException("A CRC key is required.", nameof(crc));

		_crc = crc;
	}

	/// <summary>Checks the <c>sign</c> of a payment notification (the one sent to <c>urlStatus</c>).</summary>
	/// <param name="body">The raw body, exactly as it was received.</param>
	public bool VerifyPayment(string? body) => Check(body, json => Przelewy24Signature.ForNotification(
		Number(json, "merchantId"), Number(json, "posId"), Text(json, "sessionId"), Number(json, "amount"), Number(json, "originAmount"),
		Text(json, "currency"), Number(json, "orderId"), Number(json, "methodId"), Text(json, "statement"), _crc));

	/// <summary>Checks the <c>sign</c> of a refund notification (the one sent to the refund <c>urlStatus</c>).</summary>
	/// <param name="body">The raw body, exactly as it was received.</param>
	public bool VerifyRefund(string? body) => Check(body, json => Przelewy24Signature.ForRefundNotification(
		Number(json, "orderId"), Text(json, "sessionId"), Text(json, "refundsUuid"), Number(json, "merchantId"), Number(json, "amount"),
		Text(json, "currency"), Number(json, "status"), _crc));

	private static bool Check(string? body, Func<JObject, string> expected)
	{
		if (string.IsNullOrWhiteSpace(body))
			return false;

		try
		{
			var json = JsonConvert.DeserializeObject<JObject>(body!, new JsonSerializerSettings { DateParseHandling = DateParseHandling.None });
			if (json?["sign"] is not { Type: JTokenType.String } sign)
				return false;

			return FixedTimeEquals(Encoding.ASCII.GetBytes(expected(json)), Encoding.ASCII.GetBytes(sign.ToString().Trim().ToLowerInvariant()));
		}
		catch (Exception ex) when (ex is JsonException or FormatException or ArgumentException or InvalidCastException)
		{
			return false;
		}
	}

	private static long Number(JObject json, string name) => json[name] is { Type: JTokenType.Integer } token ? (long)token : throw new FormatException(name);

	private static string Text(JObject json, string name) => json[name] is { Type: JTokenType.String } token ? token.ToString() : throw new FormatException(name);

	private static bool FixedTimeEquals(byte[] left, byte[] right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
