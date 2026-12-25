using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using Refit;

namespace PaymentProviders.Api.Przelewy24.Services.Api;

internal interface IPrzelewy24BlikApi
{
    [Post("/api/v1/paymentMethod/blik/chargeByCode")]
    Task<ApiResponse<BlikChargeByCodeResponse>> ChargeByCode([Body] RecurringParams? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/paymentMethod/blik/chargeByAlias")]
    Task<ApiResponse<BlikChargeByCodeResponse>> ChargeByAlias([Body] BlikOneClick? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/paymentMethod/blik/getAliasesByEmail/{email}")]
    Task<ApiResponse<Transaction200Blik>> ListAliasesByEmail(string email, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/paymentMethod/blik/getAliasesByEmail/{email}/custom")]
    Task<ApiResponse<Transaction200Blik>> ListCustomAliasesByEmail(string email, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
