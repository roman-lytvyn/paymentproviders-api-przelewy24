namespace PaymentProviders.Api.Przelewy24;

/// <summary>The outcome of a Przelewy24 call that answers with a body.</summary>
public class Przelewy24Response<T> : Przelewy24Response
{
	/// <summary>The parsed body of a successful call; empty when Przelewy24 answered without one.</summary>
	public T? Value { get; set; }
}
