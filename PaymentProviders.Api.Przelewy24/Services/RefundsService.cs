using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Services;

public sealed partial class RefundsService
{
    private readonly Przelewy24Transport _transport;

    internal RefundsService(Przelewy24Transport transport) => _transport = transport;

    /// <summary>Refund details for OrderID. Returns refund details based on the transaction ID.</summary>
    public Task<Przelewy24Response<TransactionRefundsInfoResponse>> GetByOrderIdAsync(string orderId, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.GetByOrderId(orderId, _transport.Headers(requestOptions), cancellationToken));
}
