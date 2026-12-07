namespace PaymentProviders.Api.Przelewy24;

/// <summary>Connection settings of a <see cref="Przelewy24ApiClient"/>.</summary>
public class Przelewy24ApiSettings
{
	/// <summary>The POS id of the shop (the same as the merchant id unless the shop has several points of sale); it is the user name of the HTTP Basic sign-in.</summary>
	public long PosId { get; set; }

	/// <summary>The API key (the report key) from the Przelewy24 panel; it is the password of the HTTP Basic sign-in.</summary>
	public string ApiKey { get; set; } = null!;

	/// <summary>Whether to call the sandbox or the production server. The default is the sandbox.</summary>
	public Przelewy24Environment Environment { get; set; } = Przelewy24Environment.Sandbox;

	/// <summary>The address of the API; when set it replaces the address of the <see cref="Environment"/>.</summary>
	public string? ApiAddress { get; set; }

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }

	internal string Address => ApiAddress ?? (Environment == Przelewy24Environment.Production ? "https://secure.przelewy24.pl" : "https://sandbox.przelewy24.pl");
}

/// <summary>The Przelewy24 server to call.</summary>
public enum Przelewy24Environment
{
	/// <summary><c>https://sandbox.przelewy24.pl</c>, which uses test data.</summary>
	Sandbox,

	/// <summary><c>https://secure.przelewy24.pl</c>, which uses live data.</summary>
	Production
}
