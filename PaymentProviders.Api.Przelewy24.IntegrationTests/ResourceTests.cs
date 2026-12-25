using PaymentProviders.Api.Przelewy24.Signing;

namespace PaymentProviders.Api.Przelewy24.IntegrationTests;

/// <summary>
/// Calls every operation of the client against the sandbox. A transaction is registered but never paid, because paying
/// takes a payer on the hosted page, so what follows a payment is answered with an error that the tests accept as the
/// sandbox's answer and the endpoint report lists, see <see cref="SandboxLimits"/>.
/// </summary>
public class ResourceTests : TestsBase
{
	[Test]
	public async Task Access_IsConfirmed()
	{
		var access = Ok(await Api.Access.TestAsync());
		Assert.That(access.Data, Is.True);
	}

	[Test]
	public async Task PaymentMethods_AreListed()
	{
		var methods = Ok(await Api.PaymentMethods.ListAsync(PaymentLanguage.English));
		Assert.That(methods.Data, Is.Not.Empty);
		Ok(await Api.PaymentMethods.ListAsync(PaymentLanguage.Polish, new PaymentMethodsListOptions { Amount = 100, Currency = "PLN" }));
	}

	[Test]
	public async Task Transaction_IsRegisteredAndRead()
	{
		var (sessionId, token) = await RegisterAsync();
		Assert.That(token, Is.Not.Empty);

		Answered(await Api.Transactions.GetBySessionIdAsync(sessionId));
		Refused(await Api.Transactions.GetBySessionIdAsync(Unique("missing")));
	}

	[Test]
	public async Task Transaction_RegisteredWithAWrongSignIsRefused()
	{
		_ = Api;
		var registration = Registration(Unique("session"));
		registration.Sign = new string('0', 96);
		Refused(await Api.Transactions.RegisterAsync(registration));
	}

	[Test]
	public async Task Transaction_IsRegisteredOffline()
	{
		var (_, token) = await RegisterAsync();
		Answered(await Api.Transactions.RegisterOfflineAsync(new TransactionRegisterOfflineRequest { Token = token }));
	}

	[Test]
	public async Task Transaction_SplitPaymentWithoutDetailsIsRefused()
	{
		Refused(await Api.Transactions.RegisterSplitPaymentAsync(new TransactionSplitPayment { MerchantId = Przelewy24TestConfig.MerchantId, PosId = Przelewy24TestConfig.PosId }));
	}

	[Test]
	public async Task Transaction_UnpaidOneIsNotVerified()
	{
		var (sessionId, _) = await RegisterAsync();
		const long orderId = 1;
		Refused(await Api.Transactions.VerifyAsync(new TransactionVerificationBody
		{
			MerchantId = Przelewy24TestConfig.MerchantId,
			PosId = Przelewy24TestConfig.PosId,
			SessionId = sessionId,
			Amount = 100,
			Currency = "PLN",
			OrderId = orderId,
			Sign = Przelewy24Signature.ForVerification(sessionId, orderId, 100, "PLN", Przelewy24TestConfig.Crc!)
		}));
	}

	[Test]
	public async Task Refund_OfAnUnknownOrderIsRefused()
	{
		Refused(await Api.Transactions.RefundAsync(new TransactionRefundJsonRequestBody
		{
			RequestId = Unique("request"),
			RefundsUuid = Guid.NewGuid().ToString(),
			Refunds = new List<RefundRequestArrayDataBasic>
			{
				new() { OrderId = 1, SessionId = Unique("missing"), Amount = 100, Description = "Integration test" }
			}
		}));
		Refused(await Api.Refunds.GetByOrderIdAsync("1"));
	}

	[Test]
	public async Task Reports_AreAnsweredOrRefused()
	{
		Answered(await Api.Reports.HistoryAsync(new ReportsHistoryOptions
		{
			DateFrom = DateTime.UtcNow.AddDays(-7).ToString("yyyyMMdd"),
			DateTo = DateTime.UtcNow.ToString("yyyyMMdd"),
			Type = ReportObjectType.Transaction
		}));
		Answered(await Api.Reports.BatchDetailsAsync(new ReportsBatchDetailsOptions { Batch = 1 }));
	}

	[Test]
	public async Task Blik_AliasesAreListedAndChargesWithoutACodeAreRefused()
	{
		var email = $"jane.doe.{Guid.NewGuid().ToString("N")[..8]}@example.com";
		Answered(await Api.Blik.ListAliasesByEmailAsync(email));
		Answered(await Api.Blik.ListCustomAliasesByEmailAsync(email));

		var (_, token) = await RegisterAsync();
		Refused(await Api.Blik.ChargeByCodeAsync(new RecurringParams { Token = token, BlikCode = "000000" }));
		Refused(await Api.Blik.ChargeByAliasAsync(new BlikOneClick { Token = token, Type = "alias", AliasValue = Unique("alias") }));
	}

	[Test]
	public async Task Cards_WithoutACardAreRefused()
	{
		var (_, token) = await RegisterAsync();
		Refused(await Api.Cards.GetInfoAsync("1"));
		Refused(await Api.Cards.ChargeAsync(new CardChargeRequestBody { Token = token }));
		Refused(await Api.Cards.ChargeWith3dsAsync(new CardChargeRequestBody { Token = token }));
		Refused(await Api.Cards.PayAsync(new CardRegisterRequestBody { TransactionToken = token }));
	}
}
