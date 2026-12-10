namespace PaymentProviders.Api.Przelewy24.IntegrationTests;

/// <summary>Endpoints no test can call successfully in the sandbox as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		["POST /api/v1/card/charge"] = "Needs the token of a card a payer registered on the hosted page.",
		["POST /api/v1/card/chargeWith3ds"] = "Needs the token of a card a payer registered on the hosted page.",
		["POST /api/v1/card/pay"] = "Needs card data that only the secured form of Przelewy24 may handle.",
		["POST /api/v1/paymentMethod/blik/chargeByAlias"] = "Needs a BLIK alias a payer created with an earlier payment.",
		["POST /api/v1/paymentMethod/blik/chargeByCode"] = "Needs a six digit BLIK code from a payer's banking app.",
	};

	/// <summary>Endpoints a run calls successfully only in some states of the account.</summary>
	public static IReadOnlyDictionary<string, string> DependingOnData { get; } = new Dictionary<string, string>
	{
		["GET /api/v1/card/info/{orderId}"] = "Needs the order of a card payment.",
		["GET /api/v1/refund/by/orderId/{orderId}"] = "Needs the order of a paid transaction, which takes a payer on the hosted page.",
		["GET /api/v1/report/batch/details"] = "Reports have to be enabled by the account manager, and a batch exists only after paid transactions.",
		["GET /api/v1/report/history"] = "Reports have to be enabled by the account manager.",
		["GET /api/v1/transaction/by/sessionId/{sessionId}"] = "Przelewy24 answers only for a transaction a payer has started paying.",
		["POST /api/v1/transaction/refund"] = "Needs a paid transaction, which takes a payer on the hosted page.",
		["POST /api/v1/transaction/register/splitpayment"] = "Needs split payment to be enabled for the shop.",
		["POST /api/v1/transaction/registerOffline"] = "Needs a payment method that is paid offline and is enabled for the shop.",
		["PUT /api/v1/transaction/verify"] = "Needs a paid transaction, which takes a payer on the hosted page.",
	};
}
