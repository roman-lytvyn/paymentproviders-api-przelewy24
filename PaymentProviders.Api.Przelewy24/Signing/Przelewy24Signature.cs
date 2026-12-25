using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Przelewy24.Signing;

/// <summary>
/// Computes the <c>sign</c> checksum Przelewy24 expects: the SHA-384 hash, in lower-case hex, of a compact JSON object
/// whose fields come in a fixed order and end with the <c>crc</c> key of the shop (unicode and slashes are not escaped).
/// </summary>
public static class Przelewy24Signature
{
	/// <summary>The sign of a transaction registration (<c>transaction/register</c> and <c>transaction/register/splitpayment</c>).</summary>
	public static string ForRegistration(string sessionId, long merchantId, long amount, string currency, string crc) =>
		Compute(("sessionId", sessionId), ("merchantId", merchantId), ("amount", amount), ("currency", currency), ("crc", crc));

	/// <summary>The sign of a transaction verification (<c>transaction/verify</c>).</summary>
	public static string ForVerification(string sessionId, long orderId, long amount, string currency, string crc) =>
		Compute(("sessionId", sessionId), ("orderId", orderId), ("amount", amount), ("currency", currency), ("crc", crc));

	/// <summary>The sign of a payment notification, in the order Przelewy24 lists the fields.</summary>
	public static string ForNotification(long merchantId, long posId, string sessionId, long amount, long originAmount, string currency, long orderId, long methodId, string statement, string crc) =>
		Compute(("merchantId", merchantId), ("posId", posId), ("sessionId", sessionId), ("amount", amount), ("originAmount", originAmount),
			("currency", currency), ("orderId", orderId), ("methodId", methodId), ("statement", statement), ("crc", crc));

	/// <summary>The sign of a refund notification.</summary>
	public static string ForRefundNotification(long orderId, string sessionId, string refundsUuid, long merchantId, long amount, string currency, long status, string crc) =>
		Compute(("orderId", orderId), ("sessionId", sessionId), ("refundsUuid", refundsUuid), ("merchantId", merchantId), ("amount", amount),
			("currency", currency), ("status", status), ("crc", crc));

	/// <summary>The hash of the given fields, in the given order.</summary>
	public static string Compute(params (string Name, object Value)[] fields)
	{
		var json = new JObject();
		foreach (var (name, value) in fields)
			json[name] = JToken.FromObject(value);

		using var sha = SHA384.Create();
		var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(json.ToString(Formatting.None)));
		return string.Concat(hash.Select(b => b.ToString("x2")));
	}
}
