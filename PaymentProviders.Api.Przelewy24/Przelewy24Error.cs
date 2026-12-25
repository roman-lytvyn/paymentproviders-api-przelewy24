namespace PaymentProviders.Api.Przelewy24;

/// <summary>The error Przelewy24 returned (the <c>error</c> and <c>code</c> fields of the answer).</summary>
public class Przelewy24Error
{
	/// <summary>The error code, such as <c>400</c> or <c>401</c>.</summary>
	public string? Code { get; set; }

	/// <summary>An explanation of the error.</summary>
	public string? Message { get; set; }

	/// <summary>The text of the answer when it is not an error object.</summary>
	public string? Text { get; set; }

	public override string ToString() => string.Join(": ", new[] { Code, Message ?? Text }.Where(text => !string.IsNullOrEmpty(text)));
}
