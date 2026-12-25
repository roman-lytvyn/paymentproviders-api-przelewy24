using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Services;

public sealed partial class BlikService
{
    private readonly Przelewy24Transport _transport;

    internal BlikService(Przelewy24Transport transport) => _transport = transport;

    /// <summary>BLIK charge by code. Allows a transaction to be charged using a T6 code. Returns a unique transaction identifier.</summary>
    public Task<Przelewy24Response<BlikChargeByCodeResponse>> ChargeByCodeAsync(RecurringParams? request = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlikApi.ChargeByCode(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BLIK charge by alias. <c>chargeByAlias</c> is a one-click payment method. It allows the customer's funds to be charged using a previously obtained alias (<c>getAliasesByEmail</c>). The obtained alias must be passed in the methodRefId parameter when registering the transaction.</summary>
    public Task<Przelewy24Response<BlikChargeByCodeResponse>> ChargeByAliasAsync(BlikOneClick? request = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlikApi.ChargeByAlias(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get aliases by email address. To obtain an alias for subsequent payments, use the "getAliasesByEmail" method. The method returns a list of aliases, together with their type and status, created for the specified email address within the merchant's account.</summary>
    public Task<Przelewy24Response<Transaction200Blik>> ListAliasesByEmailAsync(string email, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlikApi.ListAliasesByEmail(email, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get aliases by email address (custom). To obtain an alias for subsequent payments, use the "getAliasesByEmail" method. The method returns a list of aliases, together with their type and status, created for the specified email address within the merchant's account.</summary>
    public Task<Przelewy24Response<Transaction200Blik>> ListCustomAliasesByEmailAsync(string email, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlikApi.ListCustomAliasesByEmail(email, _transport.Headers(requestOptions), cancellationToken));
}
