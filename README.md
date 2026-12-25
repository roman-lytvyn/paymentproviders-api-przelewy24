# Przelewy24 API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fprzelewy24?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/przelewy24/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fprzelewy24?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/przelewy24/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fprzelewy24%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/przelewy24/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Przelewy24)](https://www.nuget.org/packages/PaymentProviders.Api.Przelewy24)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Przelewy24)](https://www.nuget.org/packages/PaymentProviders.Api.Przelewy24)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/przelewy24/-/blob/main/LICENSE)

A typed client for the Przelewy24 API: transactions, refunds, payment methods, reports, BLIK and card payments.

- **Requests authenticated.** The client signs in with your POS id and API key (HTTP Basic) and picks the sandbox or the production server.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Przelewy24's error.
- **Signing included.** `Przelewy24Signature` computes the `sign` checksum of requests and `Przelewy24WebhookVerifier` checks notifications.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Przelewy24
```

## Quick start

1. Sign in to the [Przelewy24 sandbox panel](https://sandbox.przelewy24.pl/panel) (production:
   https://panel.przelewy24.pl/).
2. Open My data > Account settings. The shop id (`posId`, same as the merchant id), the CRC key and the API key are
   there. See the [Przelewy24 docs](https://developers.przelewy24.pl/).
3. Register a transaction. The `sign` is the SHA-384 checksum of the session id, merchant id, amount (in grosz),
   currency and the CRC key of the shop:

```csharp
using PaymentProviders.Api.Przelewy24;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Signing;

var p24 = Przelewy24ApiClient.Create(posId, apiKey);

var sessionId = Guid.NewGuid().ToString();

var registered = await p24.Transactions.RegisterAsync(new TransactionRequestBody1
{
    MerchantId = merchantId,
    PosId = posId,
    SessionId = sessionId,
    Amount = 1000,
    Currency = "PLN",
    Description = "Order 1001",
    Email = "jane.doe@example.com",
    Country = "PL",
    UrlReturn = "https://shop.example.com/return",
    UrlStatus = "https://shop.example.com/p24/notifications",
    Sign = Przelewy24Signature.ForRegistration(sessionId, merchantId, 1000, "PLN", crc)
});

if (registered.IsSuccess)
    Console.WriteLine($"https://sandbox.przelewy24.pl/trnRequest/{registered.Value!.Data!.Token}");
```

`Create` calls the sandbox unless you pass `Przelewy24Environment.Production`. Send the customer to `https://secure.przelewy24.pl/trnRequest/{token}` on production. Create the client once and share it.

## Common tasks

### Verify a transaction

After the notification arrives, confirm the transaction. Without it the money is not settled:

```csharp
var verified = await p24.Transactions.VerifyAsync(new TransactionVerificationBody
{
    MerchantId = merchantId,
    PosId = posId,
    SessionId = sessionId,
    Amount = 1000,
    Currency = "PLN",
    OrderId = orderId,
    Sign = Przelewy24Signature.ForVerification(sessionId, orderId, 1000, "PLN", crc)
});

if (verified.IsSuccess)
    Console.WriteLine(verified.Value!.Data!.Status);
```

### Look up a transaction

```csharp
var transaction = await p24.Transactions.GetBySessionIdAsync(sessionId);

if (transaction.IsSuccess)
    Console.WriteLine(transaction.Value!.Data!.Status);
```

### Refund a transaction

```csharp
var refund = await p24.Transactions.RefundAsync(new TransactionRefundJsonRequestBody
{
    RequestId = Guid.NewGuid().ToString(),
    RefundsUuid = Guid.NewGuid().ToString(),
    UrlStatus = "https://shop.example.com/p24/refunds",
    Refunds = new List<RefundRequestArrayDataBasic>
    {
        new() { OrderId = orderId, SessionId = sessionId, Amount = 500, Description = "Return of item 2" }
    }
});

var refunds = await p24.Refunds.GetByOrderIdAsync(orderId.ToString());
```

### List payment methods

```csharp
var methods = await p24.PaymentMethods.ListAsync("en");

if (methods.IsSuccess)
{
    foreach (var method in methods.Value!.Data!)
        Console.WriteLine($"{method.Id}: {method.Name}");
}
```

### Charge a BLIK code

Register the transaction first, then charge the six-digit code with the token you received:

```csharp
var charge = await p24.Blik.ChargeByCodeAsync(new RecurringParams
{
    Token = registered.Value!.Data!.Token,
    BlikCode = "777123"
});
```

### List BLIK aliases and read card details

```csharp
var aliases = await p24.Blik.ListAliasesByEmailAsync("jane.doe@example.com");
var info = await p24.Cards.GetInfoAsync(orderId.ToString());
```

### Read reports

```csharp
var history = await p24.Reports.HistoryAsync(new ReportsHistoryOptions { DateFrom = "20260101", DateTo = "20260131" });
```

### Check the credentials

```csharp
var access = await p24.Access.TestAsync();
```

## Handling responses

Calls return `Przelewy24Response<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Przelewy24 accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Przelewy24 reported (`Code` and `Message`), `null` when the call succeeded |

```csharp
var response = await p24.Transactions.GetBySessionIdAsync(sessionId);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error}");
```

A call that is answered with something other than an error document, or whose body cannot be read, is reported the same
way: `Error.Text` holds the text of the answer.

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var found = await p24.Transactions.GetBySessionIdAsync(sessionId, cancellationToken: timeout.Token);
```

The environment, the address and the request timeout are settings. The second argument of the constructor takes a
logger and the third takes your own `HttpMessageHandler`, for example for a proxy:

```csharp
var client = new Przelewy24ApiClient(new Przelewy24ApiSettings
{
    PosId = posId,
    ApiKey = apiKey,
    Environment = Przelewy24Environment.Production,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Przelewy24 posts a JSON notification to the `urlStatus` of the transaction. If you do not verify the transaction, it
sends the notification again after 3, 5, 15, 30, 60, 150 and 450 minutes. The `sign` field is a SHA-384 checksum that
includes the CRC key of the shop. Check it before you trust the body, then verify the transaction:

```csharp
using PaymentProviders.Api.Przelewy24.Webhooks;

var verifier = new Przelewy24WebhookVerifier(crc);

app.MapPost("/p24/notifications", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    if (!verifier.VerifyPayment(body))
        return Results.Unauthorized();

    // Read sessionId, orderId and amount from the body, then call Transactions.VerifyAsync.
    return Results.Ok();
});
```

Use `VerifyRefund` for the notification of a refund.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var p24 = new Przelewy24ApiClient(settings, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your credentials and your customers' data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Przelewy24 account:

```
dotnet test PaymentProviders.Api.Przelewy24.UnitTests
```

The integration tests call the Przelewy24 sandbox. Provide the POS id, the API key and the CRC key of a sandbox account through the
P24_POS_ID, P24_API_KEY and P24_CRC environment variables (or a JSON file with posId, apiKey and crc members, named by
P24_KEY_FILE) and run:

```
dotnet test PaymentProviders.Api.Przelewy24.IntegrationTests
```

Without these values the tests are skipped. The webhook test additionally needs WEBHOOK_INBOX_URL and
WEBHOOK_INBOX_TOKEN: it registers a transaction whose `urlStatus` points at a public inbox. Przelewy24 sends the
notification only after a payer has paid, so the test waits for it only when P24_PAYER_PRESENT is set.

Every endpoint of the client is called, or listed with the reason in SandboxLimits.cs; the run writes
endpoints.txt with one line per endpoint, and the endpoints badge above is built from it.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because Przelewy24 requires a registered business and an activation payment before a sandbox is provided. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](LICENSE)
