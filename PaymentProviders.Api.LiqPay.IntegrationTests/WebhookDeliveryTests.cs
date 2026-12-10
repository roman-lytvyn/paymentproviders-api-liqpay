using PaymentProviders.Api.LiqPay.Webhooks;

namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>
/// Real callbacks LiqPay posts to the <c>server_url</c> of a payment, received by the webhook inbox, see
/// <see cref="WebhookInbox"/>. Skipped when the inbox is not configured. Every delivery is checked against its signature
/// as well as read.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectAsync("liqpay");
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task CardPayment_SendsASignedCallbackWithTheStatus()
	{
		var orderId = UniqueOrder("callback");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId, serverUrl: _inbox.Url)));

		var payment = await WaitForAsync(orderId, LiqPayStatuses.Success);

		Assert.That(payment.OrderId, Is.EqualTo(orderId));
		Assert.That(payment.Amount, Is.EqualTo(1.5m));
	}

	[Test]
	public async Task RefusedCardPayment_SendsACallbackWithTheError()
	{
		var orderId = UniqueOrder("callback");
		await Api.Payments.PayAsync(CardPayment(orderId, BadCard, _inbox.Url));

		var payment = await WaitForAsync(orderId, LiqPayStatuses.Failure);

		Assert.That(payment.ErrCode, Is.Not.Empty);
	}

	[Test]
	public async Task Hold_SendsACallbackWhenItIsHeldAndWhenItIsCompleted()
	{
		var orderId = UniqueOrder("callback");
		Ok(await Api.Payments.HoldAsync(CardPayment(orderId, serverUrl: _inbox.Url)));
		await WaitForAsync(orderId, LiqPayStatuses.HoldWait);

		Ok(await Api.Payments.CompleteHoldAsync(new LiqPayHoldCompletionRequest { OrderId = orderId, Amount = 1.5m }));

		var payment = await WaitForAsync(orderId, LiqPayStatuses.Success);
		Assert.That(payment.Amount, Is.EqualTo(1.5m));
	}

	[Test]
	public async Task Callback_IsAFormWithDataAndSignature()
	{
		var orderId = UniqueOrder("callback");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId, serverUrl: _inbox.Url)));

		var delivery = await _inbox.WaitForAsync(candidate => TryRead(candidate.Text)?.OrderId == orderId, Delivery, $"callback of {orderId}");

		Assert.That(delivery.Header("content-type"), Does.StartWith("application/x-www-form-urlencoded"));
		Assert.That(Form(delivery.Text).Keys, Is.SupersetOf(new[] { "data", "signature" }));
	}

	private async Task<LiqPayPayment> WaitForAsync(string orderId, string status)
	{
		var delivery = await _inbox.WaitForAsync(candidate =>
		{
			var payment = TryRead(candidate.Text);
			return payment?.OrderId == orderId && payment.Status == status;
		}, Delivery, $"callback {status} of {orderId}");

		var form = Form(delivery.Text);
		var callbacks = new LiqPayCallbacks(LiqPayTestConfig.PublicKey!, LiqPayTestConfig.PrivateKey!);
		Assert.That(callbacks.Verify(form["data"], form["signature"]), Is.True, "The signature of the callback does not match.");
		return LiqPayCallbacks.Parse(form["data"]);
	}

	private static LiqPayPayment? TryRead(string body)
	{
		try
		{
			return LiqPayCallbacks.Parse(Form(body)["data"]);
		}
		catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or ArgumentException or KeyNotFoundException)
		{
			return null;
		}
	}

	private static Dictionary<string, string> Form(string body) =>
		body.Split('&')
			.Select(pair => pair.Split('=', 2))
			.Where(pair => pair.Length == 2)
			.ToDictionary(pair => pair[0], pair => Uri.UnescapeDataString(pair[1].Replace('+', ' ')));
}
