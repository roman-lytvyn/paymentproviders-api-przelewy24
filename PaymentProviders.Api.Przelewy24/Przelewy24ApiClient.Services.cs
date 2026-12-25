using PaymentProviders.Api.Przelewy24.Services;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24;

public sealed partial class Przelewy24ApiClient
{
    public TransactionsService Transactions { get; private set; } = null!;

    public AccessService Access { get; private set; } = null!;

    public PaymentMethodsService PaymentMethods { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public ReportsService Reports { get; private set; } = null!;

    public BlikService Blik { get; private set; } = null!;

    public CardsService Cards { get; private set; } = null!;

    private void CreateServices(Przelewy24Transport transport)
    {
        Transactions = new TransactionsService(transport);
        Access = new AccessService(transport);
        PaymentMethods = new PaymentMethodsService(transport);
        Refunds = new RefundsService(transport);
        Reports = new ReportsService(transport);
        Blik = new BlikService(transport);
        Cards = new CardsService(transport);
    }
}
