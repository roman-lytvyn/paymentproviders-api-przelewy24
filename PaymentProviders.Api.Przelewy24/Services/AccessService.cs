using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Services;

public sealed partial class AccessService
{
    private readonly Przelewy24Transport _transport;

    internal AccessService(Przelewy24Transport transport) => _transport = transport;

    /// <summary>Test Access. Test the API connection. REST uses the "basicAuth" authentication standard. The login is the P24 account ID, and the password is the API key (report key) available in the “My data” section.</summary>
    public Task<Przelewy24Response<TransactionTestAccess200>> TestAsync(Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccessApi.Test(_transport.Headers(requestOptions), cancellationToken));
}
