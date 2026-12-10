using System.Text.RegularExpressions;
using PaymentProviders.Api.Przelewy24.Signing;

namespace PaymentProviders.Api.Przelewy24.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Przelewy24 sandbox, so nothing is charged. They are skipped (not
/// failed) when no sandbox account is configured, see <see cref="Przelewy24TestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static Przelewy24ApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static Przelewy24ApiClient Api
	{
		get
		{
			if (!Przelewy24TestConfig.IsComplete)
				Assert.Ignore("Set P24_POS_ID, P24_API_KEY and P24_CRC (or P24_KEY_FILE) to the data of a Przelewy24 sandbox account to run the integration tests.");

			return _client ??= new Przelewy24ApiClient(new Przelewy24ApiSettings
			{
				PosId = Przelewy24TestConfig.PosId!.Value,
				ApiKey = Przelewy24TestConfig.ApiKey!,
				Environment = Przelewy24Environment.Sandbox,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Przelewy24 accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(Przelewy24Response<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Przelewy24 refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(Przelewy24Response response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>
	/// For calls whose outcome depends on what the sandbox account has enabled: Przelewy24 carried the request out or
	/// refused it for a reason of its own, and the report shows which.
	/// </summary>
	protected static void Answered(Przelewy24Response response)
	{
		TestContext.Out.WriteLine(Describe(response));
		if (!response.IsSuccess)
			Refused(response);
	}

	/// <summary>The status and error of a response, for assertion messages. Addresses and email addresses are removed.</summary>
	protected static string Describe(Przelewy24Response response) =>
		Regex.Replace($"{(int)response.StatusCode}: {response.Error}", @"https?://\S+|[^\s@]+@[^\s@]+", "***");

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>A signed registration of a transaction of 1.00 PLN, as the shop would send it.</summary>
	protected static TransactionRequestBody1 Registration(string sessionId, string? urlStatus = null)
	{
		const long amount = 100;
		return new TransactionRequestBody1
		{
			MerchantId = Przelewy24TestConfig.MerchantId,
			PosId = Przelewy24TestConfig.PosId,
			SessionId = sessionId,
			Amount = amount,
			Currency = "PLN",
			Description = "Integration test",
			Email = $"jane.doe.{Guid.NewGuid().ToString("N")[..8]}@example.com",
			Country = "PL",
			Language = PaymentLanguage.English,
			UrlReturn = "https://example.com/return",
			UrlStatus = urlStatus,
			Sign = Przelewy24Signature.ForRegistration(sessionId, Przelewy24TestConfig.MerchantId!.Value, amount, "PLN", Przelewy24TestConfig.Crc!)
		};
	}

	/// <summary>Registers a transaction that no payer ever pays, and returns its session id and token.</summary>
	protected static async Task<(string SessionId, string Token)> RegisterAsync(string? urlStatus = null)
	{
		var sessionId = Unique("session");
		var registered = Ok(await Api.Transactions.RegisterAsync(Registration(sessionId, urlStatus)));
		Assert.That(registered.Data?.Token, Is.Not.Null.And.Not.Empty);
		return (sessionId, registered.Data!.Token!);
	}
}
