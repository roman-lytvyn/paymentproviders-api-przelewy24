using System.Net.Http.Headers;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Przelewy24.Auth;
using PaymentProviders.Api.Przelewy24.Transport;

namespace PaymentProviders.Api.Przelewy24;

/// <summary>
/// Entry point of the Przelewy24 API. Each area is a property with its operations; every call
/// returns a <see cref="Przelewy24Response{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class Przelewy24ApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">POS id, API key and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public Przelewy24ApiClient(Przelewy24ApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (settings.PosId <= 0)
			throw new ArgumentException("PosId is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ApiKey))
			throw new ArgumentException("ApiKey is required.", nameof(settings));

		HttpMessageHandler transportHandler = new Przelewy24AuthHandler(settings, innerHandler ?? new HttpClientHandler());
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(settings.Address) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Przelewy24", typeof(Przelewy24ApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new Przelewy24Transport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the sandbox or the production server.</summary>
	/// <param name="posId">The POS id of the shop.</param>
	/// <param name="apiKey">The API key from the Przelewy24 panel.</param>
	/// <param name="environment">The server to call; the sandbox when omitted.</param>
	public static Przelewy24ApiClient Create(long posId, string apiKey, Przelewy24Environment environment = Przelewy24Environment.Sandbox) =>
		new(new Przelewy24ApiSettings { PosId = posId, ApiKey = apiKey, Environment = environment });
}
