using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using PaymentProviders.Api.LiqPay.Webhooks;

namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>
/// Callbacks built from what LiqPay really answers for a payment (a callback carries the same fields as the status of
/// the payment), signed with the keys of the sandbox store the way LiqPay signs them, then verified and read. They
/// cover the verification and the parsing without a webhook inbox.
/// </summary>
public class CallbackParsingTests : TestsBase
{
	private static readonly JsonSerializerSettings SnakeCase = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() }
	};

	private static LiqPayCallbacks Callbacks => new(LiqPayTestConfig.PublicKey!, LiqPayTestConfig.PrivateKey!);

	/// <summary>The <c>data</c> and <c>signature</c> LiqPay would post for the current state of an order.</summary>
	private static async Task<(string Data, string Signature)> CallbackOf(string orderId)
	{
		var status = await Api.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = orderId });
		Assert.That(status.IsSuccess || status.Value != null, Is.True, Describe(status));

		var data = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(status.Value, SnakeCase)));
		return (data, LiqPaySignature.Sign(LiqPayTestConfig.PrivateKey!, data));
	}

	[Test]
	public async Task SuccessfulPayment_IsVerifiedAndRead()
	{
		var orderId = UniqueOrder("cb");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));

		var (data, signature) = await CallbackOf(orderId);

		Assert.That(Callbacks.Verify(data, signature), Is.True);
		var payment = LiqPayCallbacks.Parse(data);
		Assert.That(payment.OrderId, Is.EqualTo(orderId));
		Assert.That(payment.Status, Is.EqualTo(LiqPayStatuses.Success));
		Assert.That(payment.Amount, Is.EqualTo(1.5m));
		Assert.That(payment.Currency, Is.EqualTo(LiqPayCurrencies.Uah));
		Assert.That(payment.PublicKey, Is.EqualTo(LiqPayTestConfig.PublicKey));
		Assert.That(payment.PaymentId, Is.GreaterThan(0));
		Assert.That(payment.SenderCardMask, Is.Not.Empty);
		Assert.That(payment.Version, Is.EqualTo(7));
	}

	[Test]
	public async Task CallbackMatchesTheStatusRequest()
	{
		var orderId = UniqueOrder("cb");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));
		var status = Ok(await Api.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = orderId }));

		var (data, _) = await CallbackOf(orderId);
		var payment = LiqPayCallbacks.Parse(data);

		Assert.That(payment.PaymentId, Is.EqualTo(status.PaymentId));
		Assert.That(payment.Status, Is.EqualTo(status.Status));
		Assert.That(payment.Amount, Is.EqualTo(status.Amount));
		Assert.That(payment.ReceiverCommission, Is.EqualTo(status.ReceiverCommission));
		Assert.That(payment.CreateDate, Is.EqualTo(status.CreateDate));
	}

	[Test]
	public async Task FailedPayment_CarriesItsError()
	{
		var orderId = UniqueOrder("cb");
		await Api.Payments.PayAsync(CardPayment(orderId, BadCard));

		var (data, signature) = await CallbackOf(orderId);

		Assert.That(Callbacks.Verify(data, signature), Is.True);
		var payment = LiqPayCallbacks.Parse(data);
		Assert.That(payment.Status, Is.EqualTo(LiqPayStatuses.Failure));
		Assert.That(payment.ErrCode, Is.Not.Empty);
		Assert.That(payment.ErrDescription, Is.Not.Empty);
	}

	[Test]
	public async Task HeldPayment_IsReadAsWaiting()
	{
		var orderId = UniqueOrder("cb");
		Ok(await Api.Payments.HoldAsync(CardPayment(orderId)));

		var (data, signature) = await CallbackOf(orderId);

		Assert.That(Callbacks.Verify(data, signature), Is.True);
		Assert.That(LiqPayCallbacks.Parse(data).Status, Is.EqualTo(LiqPayStatuses.HoldWait));
	}

	[Test]
	public async Task RefundedPayment_IsVerifiedAndRead()
	{
		var orderId = UniqueOrder("cb");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));
		Ok(await Api.Payments.RefundAsync(new LiqPayRefundRequest { OrderId = orderId, Amount = 1.5m }));

		var (data, signature) = await CallbackOf(orderId);

		Assert.That(Callbacks.Verify(data, signature), Is.True);
		Assert.That(LiqPayCallbacks.Parse(data).OrderId, Is.EqualTo(orderId));
	}

	[Test]
	public async Task PaymentThatWaitsForAConfirmation_CarriesTheToken()
	{
		var orderId = UniqueOrder("cb");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId, ThreeDsCard)));

		var (data, signature) = await CallbackOf(orderId);

		Assert.That(Callbacks.Verify(data, signature), Is.True);
		Assert.That(LiqPayCallbacks.Parse(data).Status, Is.EqualTo(LiqPayStatuses.ThreeDsVerify));
	}

	[Test]
	public async Task ChangedCallback_IsRefused()
	{
		var orderId = UniqueOrder("cb");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));
		var (data, signature) = await CallbackOf(orderId);
		var forged = Convert.ToBase64String(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(Convert.FromBase64String(data)).Replace("\"amount\":1.5", "\"amount\":150")));

		Assert.That(forged, Is.Not.EqualTo(data));
		Assert.That(Callbacks.Verify(forged, signature), Is.False);
	}

	[Test]
	public async Task CallbackSignedWithAnotherKey_IsRefused()
	{
		var orderId = UniqueOrder("cb");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));
		var (data, _) = await CallbackOf(orderId);

		Assert.That(Callbacks.Verify(data, LiqPaySignature.Sign("another-private-key", data)), Is.False);
	}
}
