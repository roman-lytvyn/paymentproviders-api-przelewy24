using System.Net;
using PaymentProviders.Api.Przelewy24.Models;

namespace PaymentProviders.Api.Przelewy24.UnitTests;

public class RequestTests
{
	[Test]
	public async Task UsesTheSandboxByDefaultAndTheProductionServerOnRequest()
	{
		var sandbox = new StubHandler();
		await sandbox.Client().Access.TestAsync();
		var production = new StubHandler();
		await new Przelewy24ApiClient(new Przelewy24ApiSettings { PosId = 1, ApiKey = "k", Environment = Przelewy24Environment.Production }, innerHandler: production).Access.TestAsync();

		Assert.That(sandbox.Requests[0].RequestUri!.Host, Is.EqualTo("sandbox.przelewy24.pl"));
		Assert.That(production.Requests[0].RequestUri!.Host, Is.EqualTo("secure.przelewy24.pl"));
		Assert.That(sandbox.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/api/v1/testAccess"));
	}

	[Test]
	public async Task SendsTheRegistrationAsJson()
	{
		var stub = new StubHandler();

		await stub.Client().Transactions.RegisterAsync(new TransactionRequestBody1 { SessionId = "s-1", Amount = 100, Currency = "PLN", Sign = "abc" });

		Assert.That(stub.Requests[0].Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/api/v1/transaction/register"));
		Assert.That(stub.ContentTypes[0], Does.StartWith("application/json"));
		Assert.That(stub.Bodies[0], Does.Contain("\"sessionId\":\"s-1\"").And.Contain("\"sign\":\"abc\""));
	}

	[Test]
	public async Task SendsTheOptionsOfAReportAsQueryParameters()
	{
		var stub = new StubHandler();

		await stub.Client().Reports.HistoryAsync(new ReportsHistoryOptions { DateFrom = "20260101", DateTo = "20260115", Type = ReportObjectType.Refund });
		await stub.Client().PaymentMethods.ListAsync(PaymentLanguage.Polish, new PaymentMethodsListOptions { Amount = 100, Currency = "PLN" });

		Assert.That(stub.Requests[0].RequestUri!.Query, Is.EqualTo("?dateFrom=20260101&dateTo=20260115&type=refund"));
		Assert.That(stub.Requests[1].RequestUri!.AbsolutePath, Is.EqualTo("/api/v1/payment/methods/pl"));
		Assert.That(stub.Requests[1].RequestUri!.Query, Is.EqualTo("?amount=100&currency=PLN"));
	}

	[Test]
	public async Task ReturnsTheErrorWithoutThrowing()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Unauthorized, "{\"error\":\"Incorrect authentication\",\"code\":401}"));

		var result = await stub.Client().Access.TestAsync();

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(result.Error!.Code, Is.EqualTo("401"));
		Assert.That(result.Error.Message, Is.EqualTo("Incorrect authentication"));
	}

	[Test]
	public async Task KeepsTheTextOfAnAnswerThatIsNotAnErrorObject()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadGateway, "gateway down"));

		var result = await stub.Client().Access.TestAsync();

		Assert.That(result.Error!.Text, Is.EqualTo("gateway down"));
	}

	[Test]
	public void RequiresPosIdAndApiKey()
	{
		Assert.Throws<ArgumentException>(() => new Przelewy24ApiClient(new Przelewy24ApiSettings { ApiKey = "k" }));
		Assert.Throws<ArgumentException>(() => new Przelewy24ApiClient(new Przelewy24ApiSettings { PosId = 1 }));
	}
}
