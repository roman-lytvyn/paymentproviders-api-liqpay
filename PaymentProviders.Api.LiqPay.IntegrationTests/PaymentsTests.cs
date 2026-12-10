namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class PaymentsTests : TestsBase
{
	[Test]
	public async Task CardPayment_WithTheGoodTestCard_Succeeds()
	{
		var orderId = UniqueOrder();

		var payment = Ok(await Api.Payments.PayAsync(CardPayment(orderId)));

		Assert.That(payment.Status, Is.EqualTo(LiqPayStatuses.Success));
		Assert.That(payment.OrderId, Is.EqualTo(orderId));
	}

	[Test]
	public async Task CardPayment_WithTheBadTestCard_IsRefused()
	{
		var response = await Api.Payments.PayAsync(CardPayment(UniqueOrder(), BadCard));

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error, Is.Not.Null);
	}

	[Test]
	public async Task Status_ReadsAPaymentByItsOrder()
	{
		var orderId = UniqueOrder();
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));

		var payment = Ok(await Api.Payments.GetStatusAsync(orderId));

		Assert.That(payment.OrderId, Is.EqualTo(orderId));
		Assert.That(payment.Status, Is.EqualTo(LiqPayStatuses.Success));
	}

	[Test]
	public async Task Hold_IsCompleted()
	{
		var orderId = UniqueOrder("hold");

		var held = Ok(await Api.Payments.HoldAsync(CardPayment(orderId)));
		Assert.That(held.Status, Is.EqualTo(LiqPayStatuses.HoldWait));

		var completed = Ok(await Api.Payments.CompleteHoldAsync(new LiqPayHoldCompletionRequest { OrderId = orderId, Amount = 1.5m }));
		Assert.That(completed.Status, Is.EqualTo(LiqPayStatuses.Success));
	}

	[Test]
	public async Task Payment_IsRefunded()
	{
		var orderId = UniqueOrder("refund");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));

		var refund = Ok(await Api.Payments.RefundAsync(orderId, 1m));

		Assert.That(refund.Status, Is.EqualTo(LiqPayStatuses.Reversed));
	}

	[Test]
	public async Task InformationAndReceipt_AreAddedToAPayment()
	{
		var orderId = UniqueOrder("info");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));

		Ok(await Api.Payments.AddInfoAsync(orderId, "integration test"));
		Ok(await Api.Payments.SendReceiptAsync(orderId, "jane.doe@example.com", language: "en"));
	}

	[Test]
	public async Task Card_IsVerifiedWithoutAPayment()
	{
		var request = CardPayment(UniqueOrder("verify"));

		Ok(await Api.Payments.VerifyCardAsync(new LiqPayCardVerificationRequest
		{
			OrderId = request.OrderId,
			Description = request.Description,
			Card = request.Card!,
			CardExpMonth = request.CardExpMonth!,
			CardExpYear = request.CardExpYear!,
			CardCvv = request.CardCvv!,
			Ip = request.Ip!
		}));
	}
}
