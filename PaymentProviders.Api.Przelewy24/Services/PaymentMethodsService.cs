using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Services;

public sealed partial class PaymentMethodsService
{
    private readonly Przelewy24Transport _transport;

    internal PaymentMethodsService(Przelewy24Transport transport) => _transport = transport;

    /// <summary>Payment Methods. The method returns a list of available payment methods.</summary>
    public Task<Przelewy24Response<PaymentMethodsListResponse>> ListAsync(string lang, PaymentMethodsListOptions? options = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.List(lang, Przelewy24Query.From(Przelewy24Queries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));
}
