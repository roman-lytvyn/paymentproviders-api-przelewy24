using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using Refit;

namespace PaymentProviders.Api.Przelewy24.Services.Api;

internal interface IPrzelewy24CardsApi
{
    [Get("/api/v1/card/info/{orderId}")]
    Task<ApiResponse<Cardinfores>> GetInfo(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/card/chargeWith3ds")]
    Task<ApiResponse<ChargeCard3dsSuccessResponse>> ChargeWith3ds([Body] CardChargeRequestBody? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/card/charge")]
    Task<ApiResponse<ChargeCardSuccessResponse>> Charge([Body] CardChargeRequestBody? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/card/pay")]
    Task<ApiResponse<CardPaySuccessResponse>> Pay([Body] CardRegisterRequestBody? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
