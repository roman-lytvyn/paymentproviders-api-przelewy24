using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using Refit;

namespace PaymentProviders.Api.Przelewy24.Services.Api;

internal interface IPrzelewy24AccessApi
{
    [Get("/api/v1/testAccess")]
    Task<ApiResponse<TransactionTestAccess200>> Test([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
