using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Przelewy24.Models;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24.Services;

public sealed partial class CardsService
{
    private readonly Przelewy24Transport _transport;

    internal CardsService(Przelewy24Transport transport) => _transport = transport;

    /// <summary>Card info. The method returns payment card information based on a previous payment, including a reference number that allows the card to be charged without CVV authorization.</summary>
    public Task<Przelewy24Response<Cardinfores>> GetInfoAsync(string orderId, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.GetInfo(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Charge card with 3DS. The method allows a card to be charged using the reference number.</summary>
    public Task<Przelewy24Response<ChargeCard3dsSuccessResponse>> ChargeWith3dsAsync(CardChargeRequestBody? request = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.ChargeWith3ds(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Charge card. The method allows a card to be charged using the reference number.</summary>
    public Task<Przelewy24Response<ChargeCardSuccessResponse>> ChargeAsync(CardChargeRequestBody? request = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Charge(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Card Payment. This method is used to charge the customer's card. It sends the card data directly. The Merchant must hold PCI DSS certification to use this method.</summary>
    public Task<Przelewy24Response<CardPaySuccessResponse>> PayAsync(CardRegisterRequestBody? request = null, Przelewy24RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Pay(request, _transport.Headers(requestOptions), cancellationToken));
}
