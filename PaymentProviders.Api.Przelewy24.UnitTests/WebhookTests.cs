using PaymentProviders.Api.Przelewy24.Signing;
using PaymentProviders.Api.Przelewy24.Webhooks;

namespace PaymentProviders.Api.Przelewy24.UnitTests;

public class WebhookTests
{
	private const string Crc = "crc-key";

	private static string Payment(string crc = Crc, string statement = "TR-1 zażółć/ü") =>
		"{\"merchantId\":1,\"posId\":1,\"sessionId\":\"s-1\",\"amount\":100,\"originAmount\":100,\"currency\":\"PLN\",\"orderId\":55,\"methodId\":25,\"statement\":\""
		+ statement + "\",\"sign\":\"" + Przelewy24Signature.ForNotification(1, 1, "s-1", 100, 100, "PLN", 55, 25, statement, crc) + "\"}";

	[Test]
	public void HashesTheFieldsAsCompactJson()
	{
		// SHA-384 of {"sessionId":"s","merchantId":1,"amount":2,"currency":"PLN","crc":"c"}
		var expected = Convert.ToHexString(System.Security.Cryptography.SHA384.HashData(
			System.Text.Encoding.UTF8.GetBytes("{\"sessionId\":\"s\",\"merchantId\":1,\"amount\":2,\"currency\":\"PLN\",\"crc\":\"c\"}"))).ToLowerInvariant();

		Assert.That(Przelewy24Signature.ForRegistration("s", 1, 2, "PLN", "c"), Is.EqualTo(expected));
	}

	[Test]
	public void KeepsUnicodeAndSlashesUnescaped()
	{
		var expected = Convert.ToHexString(System.Security.Cryptography.SHA384.HashData(
			System.Text.Encoding.UTF8.GetBytes("{\"a\":\"ż/ü\"}"))).ToLowerInvariant();

		Assert.That(Przelewy24Signature.Compute(("a", "ż/ü")), Is.EqualTo(expected));
	}

	[Test]
	public void AcceptsAValidPaymentNotification()
	{
		Assert.That(new Przelewy24WebhookVerifier(Crc).VerifyPayment(Payment()), Is.True);
	}

	[Test]
	public void RejectsATamperedNotificationAndAWrongCrc()
	{
		var verifier = new Przelewy24WebhookVerifier(Crc);

		Assert.That(verifier.VerifyPayment(Payment().Replace("\"amount\":100", "\"amount\":1")), Is.False);
		Assert.That(verifier.VerifyPayment(Payment("other")), Is.False);
	}

	[Test]
	public void AcceptsAValidRefundNotification()
	{
		var body = "{\"orderId\":55,\"sessionId\":\"s-1\",\"refundsUuid\":\"u-1\",\"merchantId\":1,\"amount\":100,\"currency\":\"PLN\",\"status\":1,\"sign\":\""
			+ Przelewy24Signature.ForRefundNotification(55, "s-1", "u-1", 1, 100, "PLN", 1, Crc) + "\"}";

		Assert.That(new Przelewy24WebhookVerifier(Crc).VerifyRefund(body), Is.True);
		Assert.That(new Przelewy24WebhookVerifier("other").VerifyRefund(body), Is.False);
	}

	[Test]
	public void RejectsMissingAndMalformedNotifications()
	{
		var verifier = new Przelewy24WebhookVerifier(Crc);

		Assert.That(verifier.VerifyPayment(null), Is.False);
		Assert.That(verifier.VerifyPayment("not json"), Is.False);
		Assert.That(verifier.VerifyPayment("{\"merchantId\":1}"), Is.False);
		Assert.That(verifier.VerifyPayment("{\"sign\":\"x\"}"), Is.False);
		Assert.Throws<ArgumentException>(() => new Przelewy24WebhookVerifier(" "));
	}
}
