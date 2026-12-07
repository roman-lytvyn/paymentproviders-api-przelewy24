using System.Net.Http.Headers;
using System.Text;

namespace PaymentProviders.Api.Przelewy24.Auth;

/// <summary>Adds the HTTP Basic <c>Authorization</c> header: the POS id as the user name and the API key as the password.</summary>
internal sealed class Przelewy24AuthHandler : DelegatingHandler
{
	private readonly AuthenticationHeaderValue _authorization;

	public Przelewy24AuthHandler(Przelewy24ApiSettings settings, HttpMessageHandler inner) : base(inner)
	{
		var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.PosId + ":" + settings.ApiKey));
		_authorization = new AuthenticationHeaderValue("Basic", credentials);
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		request.Headers.Authorization = _authorization;
		if (!request.Headers.UserAgent.Any())
			request.Headers.TryAddWithoutValidation("User-Agent", "PaymentProviders.Api.Przelewy24");

		return base.SendAsync(request, cancellationToken);
	}
}
