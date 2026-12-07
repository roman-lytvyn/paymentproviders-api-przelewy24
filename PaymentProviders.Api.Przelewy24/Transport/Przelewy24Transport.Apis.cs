using System;
using System.Net.Http;
using PaymentProviders.Api.Przelewy24.Services.Api;
using Refit;

namespace PaymentProviders.Api.Przelewy24.Transport;

internal sealed partial class Przelewy24Transport
{
    internal IPrzelewy24TransactionsApi TransactionsApi { get; private set; } = null!;
    internal IPrzelewy24AccessApi AccessApi { get; private set; } = null!;
    internal IPrzelewy24PaymentMethodsApi PaymentMethodsApi { get; private set; } = null!;
    internal IPrzelewy24RefundsApi RefundsApi { get; private set; } = null!;
    internal IPrzelewy24ReportsApi ReportsApi { get; private set; } = null!;
    internal IPrzelewy24BlikApi BlikApi { get; private set; } = null!;
    internal IPrzelewy24CardsApi CardsApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        TransactionsApi = RestService.For<IPrzelewy24TransactionsApi>(client("default"), refitSettings);
        AccessApi = RestService.For<IPrzelewy24AccessApi>(client("default"), refitSettings);
        PaymentMethodsApi = RestService.For<IPrzelewy24PaymentMethodsApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<IPrzelewy24RefundsApi>(client("default"), refitSettings);
        ReportsApi = RestService.For<IPrzelewy24ReportsApi>(client("default"), refitSettings);
        BlikApi = RestService.For<IPrzelewy24BlikApi>(client("default"), refitSettings);
        CardsApi = RestService.For<IPrzelewy24CardsApi>(client("default"), refitSettings);
    }
}
