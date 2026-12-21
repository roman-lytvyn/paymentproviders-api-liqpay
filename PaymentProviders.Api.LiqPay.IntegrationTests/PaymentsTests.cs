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

		var payment = Ok(await Api.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = orderId }));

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

		var refund = Ok(await Api.Payments.RefundAsync(new LiqPayRefundRequest { OrderId = orderId, Amount = 1m }));

		Assert.That(refund.Status, Is.EqualTo(LiqPayStatuses.Reversed));
	}

	[Test]
	public async Task InformationAndReceipt_AreAddedToAPayment()
	{
		var orderId = UniqueOrder("info");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));

		Ok(await Api.Payments.AddInfoAsync(new LiqPayPaymentInfoRequest { OrderId = orderId, Info = "integration test" }));
		Ok(await Api.Payments.SendReceiptAsync(new LiqPayReceiptRequest { OrderId = orderId, Email = "jane.doe@example.com", Language = "en" }));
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

	[Test]
	public async Task Payment_WaitsForThePhoneThenForAPassword()
	{
		var orderId = UniqueOrder("phone");

		var waiting = Ok(await Api.Payments.PayAsync(CardPayment(orderId, PhoneVerifyCard)));
		Assert.That(waiting.Status, Is.EqualTo(LiqPayStatuses.PhoneVerify));
		Assert.That(waiting.ConfirmToken, Is.Not.Empty);

		var asked = Ok(await Api.Payments.ConfirmAsync(new LiqPayConfirmRequest { ConfirmToken = waiting.ConfirmToken!, Phone = Phone }));
		Assert.That(asked.Status, Is.EqualTo(LiqPayStatuses.OtpVerify));
		Assert.That(asked.ConfirmToken, Is.Not.Empty);

		RefusedWith(await Api.Payments.ConfirmAsync(new LiqPayConfirmRequest { ConfirmToken = asked.ConfirmToken!, Otp = "0000" }), "err_sms_otp");

		var status = Ok(await Api.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = orderId }));
		Assert.That(status.Status, Is.EqualTo(LiqPayStatuses.OtpVerify));
	}

	[Test]
	public async Task Payment_WithAPhone_SkipsTheQuestionForIt()
	{
		var request = CardPayment(UniqueOrder("otp"), PhoneVerifyCard);
		request.Phone = Phone;

		var waiting = Ok(await Api.Payments.PayAsync(request));

		Assert.That(waiting.Status, Is.EqualTo(LiqPayStatuses.OtpVerify));
		Assert.That(waiting.ConfirmToken, Is.Not.Empty);
	}

	[Test]
	public async Task Payment_ThatNeedsThreeDs_PointsToTheCheck()
	{
		var waiting = Ok(await Api.Payments.PayAsync(CardPayment(UniqueOrder("3ds"), ThreeDsCard)));

		Assert.That(waiting.Status, Is.EqualTo(LiqPayStatuses.ThreeDsVerify));
		Assert.That(waiting.RedirectTo, Does.StartWith("https://"));
	}

	[Test]
	public async Task Confirmation_OfAnUnknownToken_IsRefused()
	{
		RefusedWith(await Api.Payments.ConfirmAsync(new LiqPayConfirmRequest { ConfirmToken = "unknown-token" }), "err_cache");
	}

	[Test]
	public async Task ThreeDsCheck_ReportsTheStatusOfTheCard()
	{
		var request = CardPayment(UniqueOrder("mpi"));

		var check = Ok(await Api.Payments.CheckThreeDsAsync(new LiqPayMpiRequest
		{
			OrderId = request.OrderId,
			Amount = request.Amount,
			Currency = request.Currency,
			Description = request.Description,
			Card = request.Card!,
			CardExpMonth = request.CardExpMonth!,
			CardExpYear = request.CardExpYear!,
			CardCvv = request.CardCvv!,
			Ip = request.Ip!,
			Email = request.SenderEmail!,
			ThreeDsInfo = new LiqPayThreeDsInfo
			{
				NotificationUrl = "https://example.com/3ds",
				RequestorUrl = "https://example.com",
				BrowserAcceptHeader = "text/html",
				BrowserUserAgent = "Mozilla/5.0",
				BrowserLanguage = "en",
				BrowserColorDepth = "24",
				BrowserScreenHeight = "800",
				BrowserScreenWidth = "1200",
				BrowserTimeZone = "-120"
			}
		}));

		Assert.That(check.Status, Is.EqualTo(LiqPayStatuses.Success));
		Assert.That(check.MpiStatus, Is.Not.Empty);
	}

	[Test]
	public async Task QrPayment_WaitsForTheCustomer()
	{
		var payment = Ok(await Api.Payments.PayByQrAsync(new LiqPayCodePaymentRequest
		{
			OrderId = UniqueOrder("qr"),
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test"
		}));

		Assert.That(payment.Status, Is.EqualTo(LiqPayStatuses.WaitQr));
		Assert.That(payment.QrCode, Is.Not.Empty);
	}

	[Test]
	public async Task Payment_IsPrepared()
	{
		var prepared = Ok(await Api.Payments.PrepareAsync(new LiqPayPrepareRequest
		{
			OrderId = UniqueOrder("prepare"),
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test"
		}));

		Assert.That(prepared.UrlCheckout, Does.StartWith("https://"));
	}

	[Test]
	public async Task StaticQrCode_IsCreated()
	{
		var qr = Ok(await Api.Payments.CreateStaticQrAsync(new LiqPayStaticQrRequest
		{
			OrderId = UniqueOrder("static"),
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test"
		}));

		Assert.That(qr.Status, Is.EqualTo("active"));
		Assert.That(qr.QrData, Is.Not.Empty);
		Assert.That(qr.Url, Does.StartWith("https://"));
		Assert.That(qr.Amount, Is.EqualTo(1.5m));
	}

	[Test]
	public async Task CashPayment_IsRefusedInTheSandbox()
	{
		RefusedWith(await Api.Payments.PayCashAsync(new LiqPayCodePaymentRequest
		{
			OrderId = UniqueOrder("cash"),
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test"
		}), "sandbox_action_not_allowed");
	}

	[Test]
	public async Task Payment_ByAnUnknownToken_IsRefused()
	{
		RefusedWith(await Api.Payments.PayByTokenAsync(new LiqPayTokenPaymentRequest
		{
			OrderId = UniqueOrder("token"),
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test",
			CardToken = "unknown-token"
		}), "err_card_token_not_found");
	}

	[Test]
	public async Task Status_OfAnUnknownOrder_IsNotFound()
	{
		RefusedWith(await Api.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = UniqueOrder("none") }), "payment_not_found");
	}

	[Test]
	public async Task Payment_WithTheSameOrderTwice_IsRefused()
	{
		var request = CardPayment(UniqueOrder("twice"));
		Ok(await Api.Payments.PayAsync(request));

		var second = await Api.Payments.PayAsync(request);

		Assert.That(second.IsSuccess, Is.False);
	}
}
