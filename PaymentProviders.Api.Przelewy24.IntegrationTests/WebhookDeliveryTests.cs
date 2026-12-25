using PaymentProviders.Api.Przelewy24.Webhooks;

namespace PaymentProviders.Api.Przelewy24.IntegrationTests;

/// <summary>
/// The notification Przelewy24 sends to the <c>urlStatus</c> of a transaction. Each test registers a transaction that
/// points at a channel of the webhook inbox, see <see cref="WebhookInbox"/>. Przelewy24 sends the notification only
/// after a payer has paid on the hosted page, so the test waits for it only when <c>P24_PAYER_PRESENT</c> is set, and
/// checks its sign with <see cref="Przelewy24WebhookVerifier"/>. Skipped when no inbox is configured.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectAsync("przelewy24");
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task PaidTransaction_SendsASignedNotification()
	{
		var (sessionId, _) = await RegisterAsync(_inbox.Url);
		if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("P24_PAYER_PRESENT")))
			Assert.Ignore("The notification follows a payment, which needs a payer on the hosted page; set P24_PAYER_PRESENT while paying the registered transaction by hand.");

		var delivery = await _inbox.WaitForAsync(candidate => candidate.Text.Contains(sessionId, StringComparison.Ordinal), Delivery, $"the notification of {sessionId}");
		Assert.That(new Przelewy24WebhookVerifier(Przelewy24TestConfig.Crc!).VerifyPayment(delivery.Text), Is.True, "The sign of the delivery does not match.");
	}
}
