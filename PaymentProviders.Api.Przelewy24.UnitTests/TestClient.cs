namespace PaymentProviders.Api.Przelewy24.UnitTests;

public static class TestClient
{
	public static Przelewy24ApiClient Client(this StubHandler stub) =>
		new(new Przelewy24ApiSettings { PosId = 12345, ApiKey = "key-1" }, innerHandler: stub);

	public static string Header(this HttpRequestMessage request, string name) =>
		request.Headers.TryGetValues(name, out var values) ? string.Join(",", values) : "";

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		// base64 of "12345:key-1"
		Assert.That(request.Headers.Authorization?.Scheme, Is.EqualTo("Basic"));
		Assert.That(request.Headers.Authorization?.Parameter, Is.EqualTo("MTIzNDU6a2V5LTE="));
	}
}
