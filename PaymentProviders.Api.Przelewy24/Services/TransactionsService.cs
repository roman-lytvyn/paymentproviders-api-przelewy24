using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Services;

public sealed partial class TransactionsService
{
    private readonly Przelewy24Transport _transport;

    internal TransactionsService(Przelewy24Transport transport) => _transport = transport;

    /// <summary>Transaction registration.</summary>
    public Task<Przelewy24Response<TransactionRegistrationResponse>> RegisterAsync(TransactionRequestBody1 request, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Register(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Transaction verification.</summary>
    public Task<Przelewy24Response<TransactionVerificationResponse>> VerifyAsync(TransactionVerificationBody? request = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Verify(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Transaction refund. Refund one or more transactions.</summary>
    public Task<Przelewy24Response<TransactionRefund201>> RefundAsync(TransactionRefundJsonRequestBody request, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Refund(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Register offline transaction. This method allows offline payments to be registered. To use it, first register a standard payment transaction using the transaction/register method. Additionally, the method parameter can be used to specify the bank through which the payment will be made.</summary>
    public Task<Przelewy24Response<TransactionRegistrationOffline200>> RegisterOfflineAsync(TransactionRegisterOfflineRequest request, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.RegisterOffline(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Split Payment. A Split Payment is processed using a previously registered token, in a process analogous to transaction/register. When registering the token, add the splitPaymentDetails object intended for this transaction type.</summary>
    public Task<Przelewy24Response<TransactionRegistrationResponse>> RegisterSplitPaymentAsync(TransactionSplitPayment? request = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.RegisterSplitPayment(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Transaction details by <c>sessionId</c>. The method returns transaction information based on the <c>sessionId</c> field.</summary>
    public Task<Przelewy24Response<TransactionBySessionIdSuccessResponse>> GetBySessionIdAsync(string sessionId, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.GetBySessionId(sessionId, _transport.Headers(requestOptions), cancellationToken));
}
