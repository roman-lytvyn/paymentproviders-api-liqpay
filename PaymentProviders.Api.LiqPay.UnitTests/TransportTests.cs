using System.Net;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.UnitTests;

public class TransportTests : ClientTestBase
{
	[Test]
	public async Task ARequestIsASignedForm()
	{
		var (client, handler) = Create();

		await client.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" });

		var request = handler.Requests.Single();
		Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(request.RequestUri!.ToString(), Is.EqualTo("https://www.liqpay.ua/api/request"));
		Assert.That(handler.ContentTypes.Single(), Is.EqualTo("application/x-www-form-urlencoded"));
		var form = Form(handler);
		Assert.That(form["signature"], Is.EqualTo(LiqPaySignature.Sign(PrivateKey, form["data"])));
		var sent = Sent(handler);
		Assert.That((int)sent["version"]!, Is.EqualTo(7));
		Assert.That((string?)sent["public_key"], Is.EqualTo(PublicKey));
		Assert.That((string?)sent["action"], Is.EqualTo("status"));
		Assert.That((string?)sent["order_id"], Is.EqualTo("order-1"));
		Assert.That(handler.Bodies.Single(), Does.Not.Contain(PrivateKey));
	}

	[Test]
	public async Task AnErrorAnswerIsReturnedAsAnError()
	{
		var (client, _) = Create("{\"result\":\"error\",\"status\":\"error\",\"err_code\":\"err_auth\",\"err_description\":\"Not authorised\"}");

		var response = await client.Payments.RefundAsync(new LiqPayRefundRequest { OrderId = "order-1", Amount = 1m });

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Code, Is.EqualTo("err_auth"));
		Assert.That(response.Error.Message, Is.EqualTo("Not authorised"));
		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
	}

	[Test]
	public async Task AFailedPaymentIsAnErrorThatKeepsTheDetails()
	{
		var (client, _) = Create("{\"result\":\"ok\",\"status\":\"failure\",\"err_code\":\"limit\",\"payment_id\":7}");

		var response = await client.Payments.PayAsync(new LiqPayCardPaymentRequest { OrderId = "order-1" });

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Code, Is.EqualTo("limit"));
		Assert.That(response.Value!.PaymentId, Is.EqualTo(7));
	}

	[Test]
	public async Task TheStatusOfAFailedPaymentIsASuccessfulCall()
	{
		var (client, _) = Create("{\"result\":\"ok\",\"status\":\"failure\",\"err_code\":\"limit\",\"payment_id\":7,\"amount\":\"10.50\"}");

		var response = await client.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" });

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Status, Is.EqualTo(LiqPayStatuses.Failure));
		Assert.That(response.Value.Amount, Is.EqualTo(10.50m));
	}

	[Test]
	public async Task AStatusRequestThatFindsNothingIsAnError()
	{
		var (client, _) = Create("{\"result\":\"error\",\"status\":\"error\",\"err_code\":\"payment_not_found\"}");

		var response = await client.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" });

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Code, Is.EqualTo("payment_not_found"));
	}

	[Test]
	public async Task APaymentThatWaitsForTheCustomerIsASuccessfulCall()
	{
		var (client, _) = Create("{\"result\":\"ok\",\"status\":\"3ds_verify\",\"confirm_token\":\"token-1\",\"is_3ds\":true}");

		var response = await client.Payments.PayAsync(new LiqPayCardPaymentRequest { OrderId = "order-1" });

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.ConfirmToken, Is.EqualTo("token-1"));
		Assert.That(response.Value.Is3Ds, Is.True);
	}

	[TestCase("<html>Bad gateway</html>", HttpStatusCode.BadGateway, "<html>Bad gateway</html>")]
	[TestCase("", HttpStatusCode.InternalServerError, "InternalServerError")]
	public async Task AnAnswerThatIsNotAnObjectIsAnError(string body, HttpStatusCode status, string message)
	{
		var (client, _) = Create(body, status);

		var response = await client.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" });

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Message, Is.EqualTo(message));
		Assert.That(response.Value, Is.Null);
	}

	[Test]
	public async Task AnAnswerThatIsAnArrayIsAnError()
	{
		var (client, _) = Create("[1]");

		var response = await client.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" });

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Message, Is.Not.Empty);
		Assert.That(response.Value, Is.Null);
	}

	[Test]
	public async Task AnUnreadableValueIsAnError()
	{
		var (client, _) = Create("{\"result\":\"ok\",\"payment_id\":\"not-a-number\"}");

		var response = await client.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" });

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error!.Message, Is.Not.Empty);
	}

	[Test]
	public void ANetworkFailureIsThrown()
	{
		var handler = new StubHandler(_ => throw new HttpRequestException("no network"));
		var client = new LiqPayApiClient(new LiqPayApiSettings { PublicKey = PublicKey, PrivateKey = PrivateKey }, innerHandler: handler);

		Assert.ThrowsAsync<HttpRequestException>(() => client.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" }));
	}

	[Test]
	public async Task TheLoggerReceivesTheRequest()
	{
		var logger = new Recorder();
		var handler = new StubHandler();
		var client = new LiqPayApiClient(new LiqPayApiSettings { PublicKey = PublicKey, PrivateKey = PrivateKey }, logger, handler);

		await client.Subscriptions.CancelAsync(new LiqPayOrderRequest { OrderId = "order-1" });

		Assert.That(logger.Count, Is.GreaterThan(0));
	}

	[Test]
	public void BothKeysAreRequired()
	{
		Assert.Throws<ArgumentException>(() => LiqPayApiClient.Create("", PrivateKey));
		Assert.Throws<ArgumentException>(() => LiqPayApiClient.Create(PublicKey, " "));
		Assert.Throws<ArgumentNullException>(() => _ = new LiqPayApiClient(null!));
		Assert.That(LiqPayApiClient.Create(PublicKey, PrivateKey).Payments, Is.Not.Null);
	}

	private sealed class Recorder : IApiLogger
	{
		public int Count { get; private set; }

		public Task LogAsync(ApiLogItem item)
		{
			Count++;
			return Task.CompletedTask;
		}
	}
}
