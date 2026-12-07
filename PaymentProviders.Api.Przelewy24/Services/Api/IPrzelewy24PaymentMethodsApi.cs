using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using Refit;

namespace PaymentProviders.Api.Przelewy24.Services.Api;

internal interface IPrzelewy24PaymentMethodsApi
{
    [Get("/api/v1/payment/methods/{lang}")]
    Task<ApiResponse<PaymentMethodsListResponse>> List(string lang, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
