using System.Net;

namespace PaymentProviders.Api.Przelewy24;

/// <summary>The outcome of one Przelewy24 call. API errors are returned here, not thrown.</summary>
public partial class Przelewy24Response
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Przelewy24 returned, when the call failed.</summary>
	public Przelewy24Error? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
