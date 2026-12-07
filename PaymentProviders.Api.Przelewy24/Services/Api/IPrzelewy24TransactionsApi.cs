using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using Refit;

namespace PaymentProviders.Api.Przelewy24.Services.Api;

internal interface IPrzelewy24TransactionsApi
{
    [Post("/api/v1/transaction/register")]
    Task<ApiResponse<TransactionRegistrationResponse>> Register([Body] TransactionRequestBody1 request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/api/v1/transaction/verify")]
    Task<ApiResponse<TransactionVerificationResponse>> Verify([Body] TransactionVerificationBody? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/transaction/refund")]
    Task<ApiResponse<TransactionRefund201>> Refund([Body] TransactionRefundJsonRequestBody request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/transaction/registerOffline")]
    Task<ApiResponse<TransactionRegistrationOffline200>> RegisterOffline([Body] TransactionRegisterOfflineRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/transaction/register/splitpayment")]
    Task<ApiResponse<TransactionRegistrationResponse>> RegisterSplitPayment([Body] TransactionSplitPayment? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/transaction/by/sessionId/{sessionId}")]
    Task<ApiResponse<TransactionBySessionIdSuccessResponse>> GetBySessionId(string sessionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
