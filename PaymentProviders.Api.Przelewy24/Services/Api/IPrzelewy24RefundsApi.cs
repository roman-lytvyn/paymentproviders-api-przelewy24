using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using Refit;

namespace PaymentProviders.Api.Przelewy24.Services.Api;

internal interface IPrzelewy24RefundsApi
{
    [Get("/api/v1/refund/by/orderId/{orderId}")]
    Task<ApiResponse<TransactionRefundsInfoResponse>> GetByOrderId(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
