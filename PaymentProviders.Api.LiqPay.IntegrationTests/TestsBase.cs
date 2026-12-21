namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call LiqPay with the keys of a sandbox store. They are skipped (not failed)
/// when no keys are configured, see <see cref="LiqPayTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	/// <summary>The test card that LiqPay accepts in the sandbox.</summary>
	protected const string GoodCard = "4242424242424242";

	/// <summary>The test card whose payments wait for the customer's phone number, then for a one time password.</summary>
	protected const string PhoneVerifyCard = "4000000000003089";

	/// <summary>The test card whose payments wait for a 3-D Secure check.</summary>
	protected const string ThreeDsCard = "4000000000003063";

	/// <summary>A phone number the sandbox accepts.</summary>
	protected const string Phone = "380991112233";

	/// <summary>The test card that LiqPay refuses with the error <c>limit</c> in the sandbox.</summary>
	protected const string BadCard = "4000000000000002";

	private static LiqPayApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static LiqPayApiClient Api
	{
		get
		{
			if (!LiqPayTestConfig.IsComplete)
				Assert.Ignore("Set LIQPAY_PUBLIC_KEY and LIQPAY_PRIVATE_KEY (or LIQPAY_KEY_FILE) to the keys of a LiqPay sandbox store to run the integration tests.");

			return _client ??= new LiqPayApiClient(new LiqPayApiSettings
			{
				PublicKey = LiqPayTestConfig.PublicKey!,
				PrivateKey = LiqPayTestConfig.PrivateKey!,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless LiqPay accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(LiqPayResponse<T> response) where T : class
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless LiqPay refused the call with the given error code.</summary>
	protected static void RefusedWith<T>(LiqPayResponse<T> response, string code) where T : class
	{
		Assert.That(response.IsSuccess, Is.False, "LiqPay accepted a call that is expected to be refused.");
		Assert.That(response.Error?.Code, Is.EqualTo(code), Describe(response));
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe<T>(LiqPayResponse<T> response) where T : class =>
		$"{(int)response.StatusCode}: {response.Error?.Code} {response.Error?.Message}";

	/// <summary>An order id that no earlier run has used.</summary>
	protected static string UniqueOrder(string prefix = "order") => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>A card payment with the good test card.</summary>
	protected static LiqPayCardPaymentRequest CardPayment(string orderId, string card = GoodCard, string? serverUrl = null) => new()
	{
		OrderId = orderId,
		Amount = 1.5m,
		Currency = LiqPayCurrencies.Uah,
		Description = "Integration test",
		Card = card,
		CardExpMonth = "12",
		CardExpYear = (DateTime.UtcNow.Year % 100 + 2).ToString(),
		CardCvv = "123",
		Ip = "203.0.113.10",
		SenderEmail = "jane.doe@example.com",
		ServerUrl = serverUrl
	};
}
