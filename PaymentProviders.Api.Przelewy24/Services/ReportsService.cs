using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Services;

public sealed partial class ReportsService
{
    private readonly Przelewy24Transport _transport;

    internal ReportsService(Przelewy24Transport transport) => _transport = transport;

    /// <summary>Transaction history. To enable this functionality, contact your account manager using the contact form. The method returns information about batches (<c>batch</c>), transactions, and refunds within the specified time range. Pagination To retrieve the next page, send a <c>report/history</c> request with the <c>token</c> parameter, for example: GET https://secure.przelewy24.pl/api/v1/report/history/{token}</summary>
    public Task<Przelewy24Response<HistoryResponse200Body>> HistoryAsync(ReportsHistoryOptions? options = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.History(Przelewy24Query.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Batch information. To enable this functionality, contact your account manager using the contact form. The method returns all transactions and refunds paid in the specified batch (<c>batch</c>). Pagination To retrieve the next page, send a <c>report/batch/details</c> request with the <c>token</c> parameter, for example: GET https://secure.przelewy24.pl/api/v1/report/batch/details/{token}</summary>
    public Task<Przelewy24Response<BatchDetails200ResponseBody>> BatchDetailsAsync(ReportsBatchDetailsOptions? options = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.BatchDetails(Przelewy24Query.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
