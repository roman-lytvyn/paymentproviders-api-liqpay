using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Models;

namespace PaymentProviders.Api.LiqPay.UnitTests;

public class ActionTests : ClientTestBase
{
	private static readonly (string Action, Func<LiqPayApiClient, Task> Call)[] Calls =
	{
		("pay", c => c.Payments.PayAsync(new LiqPayCardPaymentRequest())),
		("hold", c => c.Payments.HoldAsync(new LiqPayCardPaymentRequest())),
		("hold_completion", c => c.Payments.CompleteHoldAsync(new LiqPayHoldCompletionRequest())),
		("paytoken", c => c.Payments.PayByTokenAsync(new LiqPayTokenPaymentRequest())),
		("paycash", c => c.Payments.PayCashAsync(new LiqPayCodePaymentRequest())),
		("payqr", c => c.Payments.PayByQrAsync(new LiqPayCodePaymentRequest())),
		("staticQrCreate", c => c.Payments.CreateStaticQrAsync(new LiqPayStaticQrRequest())),
		("payment_prepare", c => c.Payments.PrepareAsync(new LiqPayPrepareRequest())),
		("mpi", c => c.Payments.CheckThreeDsAsync(new LiqPayMpiRequest())),
		("cardverification", c => c.Payments.VerifyCardAsync(new LiqPayCardVerificationRequest())),
		("confirm", c => c.Payments.ConfirmAsync(new LiqPayConfirmRequest { ConfirmToken = "t" })),
		("status", c => c.Payments.GetStatusAsync(new LiqPayOrderRequest { OrderId = "order-1" })),
		("refund", c => c.Payments.RefundAsync(new LiqPayRefundRequest { OrderId = "order-1", Amount = 1m })),
		("data", c => c.Payments.AddInfoAsync(new LiqPayPaymentInfoRequest { OrderId = "order-1", Info = "info" })),
		("ticket", c => c.Payments.SendReceiptAsync(new LiqPayReceiptRequest { OrderId = "order-1", Email = "jane.doe@example.com" })),
		("subscribe", c => c.Subscriptions.CreateAsync(new LiqPaySubscriptionRequest())),
		("subscribe_update", c => c.Subscriptions.UpdateAsync(new LiqPaySubscriptionUpdateRequest())),
		("unsubscribe", c => c.Subscriptions.CancelAsync(new LiqPayOrderRequest { OrderId = "order-1" })),
		("invoice_send", c => c.Invoices.SendAsync(new LiqPayInvoiceRequest())),
		("invoice_cancel", c => c.Invoices.CancelAsync(new LiqPayOrderRequest { OrderId = "order-1" })),
		("invoice_units_get_list", c => c.Invoices.ListUnitsAsync()),
		("invoice_units_get_list_by_lang", c => c.Invoices.ListUnitsByLanguageAsync(new LiqPayUnitsRequest { Language = "uk", HideLanguageInNames = true })),
		("token_create", c => c.Tokens.CreateAsync(new LiqPayTokenCreateRequest())),
		("token_create_unique", c => c.Tokens.CreateUniqueAsync(new LiqPayTokenCreateRequest())),
		("token_update", c => c.Tokens.UpdateAsync(new LiqPayTokenUpdateRequest { CardToken = "t", CardTokenAction = LiqPayTokenActions.Delete })),
		("p2pcredit", c => c.Transfers.PayOutAsync(new LiqPayPayoutRequest())),
		("p2pdebit", c => c.Transfers.DebitCardAsync(new LiqPayCardDebitRequest())),
		("reports", c => c.Reports.GetPaymentsAsync(new LiqPayArchiveRequest())),
		("reports_compensation", c => c.Reports.GetCompensationsAsync(new LiqPayCompensationRequest { Date = "2021-11-23" })),
		("reports_compensation", c => c.Reports.GetCompensationsAsync(new LiqPayCompensationRequest { CompensationId = 1 })),
		("register", c => c.Reports.GetRegisterAsync(new LiqPayRegisterRequest { Date = "2021-11-23" })),
		("reports_compensation_file", c => c.Reports.RequestRegisterFileAsync(new LiqPayRegisterFileRequest())),
		("reports_compensation_file_status", c => c.Reports.GetRegisterFileStatusAsync(new LiqPayRegisterFileStatusRequest { RegisterToken = "t" })),
		("agent_info_merchant", c => c.Partners.GetStoreAsync(new LiqPayStoreRequest { MerchantPublicKey = "i1" })),
		("agent_info_user", c => c.Partners.FindStoreByPhoneAsync(new LiqPayStoreByPhoneRequest { Phone = "380950000001" })),
		("agent_shop_create", c => c.Partners.CreateStoreAsync(new LiqPayShopRequest())),
		("agent_shop_edit", c => c.Partners.UpdateStoreAsync(new LiqPayShopRequest())),
		("agent_shop_register", c => c.Partners.RegisterStoreAsync(new LiqPayShopRequest())),
		("agent_info_mcc_codes", c => c.Partners.ListMccCodesAsync(new LiqPayMccCodesRequest { Language = "uk" })),
		("agent_info_mcc_docs", c => c.Partners.ListMccDocumentsAsync(new LiqPayMccDocumentsRequest { MccCode = "5411", Language = "uk" }))
	};

	private static IEnumerable<TestCaseData> Cases() =>
		Calls.Select((call, index) => new TestCaseData(index).SetName($"{{m}}({call.Action}, {index})"));

	[TestCaseSource(nameof(Cases))]
	public async Task EveryMethodSendsItsAction(int index)
	{
		var (client, handler) = Create();

		await Calls[index].Call(client);

		Assert.That((string?)Sent(handler)["action"], Is.EqualTo(Calls[index].Action));
		var url = Calls[index].Action == "agent_shop_register"
			? "https://www.liqpay.ua/api/registration/request"
			: "https://www.liqpay.ua/api/request";
		Assert.That(handler.Requests.Single().RequestUri!.ToString(), Is.EqualTo(url));
	}

	[Test]
	public async Task APaymentIsSentWithLiqPayNames()
	{
		var (client, handler) = Create();

		await client.Payments.PayAsync(new LiqPayCardPaymentRequest
		{
			OrderId = "order-1", Amount = 10.50m, Currency = LiqPayCurrencies.Uah, Description = "Книга",
			Card = "4242424242424242", CardExpMonth = "03", CardExpYear = "30", CardCvv = "111",
			DsTransId = "ds-1", PayType = LiqPayWalletTypes.GooglePay, RecurringByToken = "1", IsRecurring = false,
			SplitRules = new() { new LiqPaySplitRule { PublicKey = "i2", Amount = 2m, CommissionPayer = "sender" } }
		});

		var sent = Sent(handler);
		Assert.That((decimal)sent["amount"]!, Is.EqualTo(10.50m));
		Assert.That((string?)sent["description"], Is.EqualTo("Книга"));
		Assert.That((string?)sent["card_exp_month"], Is.EqualTo("03"));
		Assert.That((string?)sent["dsTransID"], Is.EqualTo("ds-1"));
		Assert.That((string?)sent["paytype"], Is.EqualTo("gpay"));
		Assert.That((string?)sent["recurringbytoken"], Is.EqualTo("1"));
		Assert.That((bool)sent["is_recurring"]!, Is.False);
		Assert.That((string?)sent["split_rules"]![0]!["commission_payer"], Is.EqualTo("sender"));
		Assert.That(sent.ContainsKey("phone"), Is.False);
	}

	[Test]
	public async Task DatesAreSentInTheFormatOfTheOperation()
	{
		var date = new DateTimeOffset(2021, 11, 23, 12, 30, 0, TimeSpan.FromHours(2));

		var (client, handler) = Create();
		await client.Subscriptions.CreateAsync(new LiqPaySubscriptionRequest
			{ SubscribeDateStart = date, SubscribePeriodicity = LiqPayPeriodicities.Month });
		Assert.That((string?)Sent(handler)["subscribe_date_start"], Is.EqualTo("2021-11-23 10:30:00"));
		Assert.That((string?)Sent(handler)["subscribe"], Is.EqualTo("1"));

		(client, handler) = Create();
		await client.Reports.GetPaymentsAsync(new LiqPayArchiveRequest { DateFrom = date, DateTo = date });
		Assert.That((long)Sent(handler)["date_from"]!, Is.EqualTo(date.ToUnixTimeMilliseconds()));
		Assert.That((string?)Sent(handler)["resp_format"], Is.EqualTo("json"));

		(client, handler) = Create();
		await client.Payments.CreateStaticQrAsync(new LiqPayStaticQrRequest { FinalDate = date });
		Assert.That((long)Sent(handler)["final_date"]!, Is.EqualTo(date.ToUnixTimeSeconds()));
	}

	[Test]
	public async Task NestedBrowserDataKeepsItsNames()
	{
		var (client, handler) = Create();

		await client.Payments.CheckThreeDsAsync(new LiqPayMpiRequest
		{
			ThreeDsInfo = new LiqPayThreeDsInfo { NotificationUrl = "https://shop.example.com/3ds", BrowserTimeZone = "-120" }
		});

		var info = (JObject)Sent(handler)["threeDSInfo"]!;
		Assert.That((string?)info["notificationURL"], Is.EqualTo("https://shop.example.com/3ds"));
		Assert.That((string?)info["browserTZ"], Is.EqualTo("-120"));
	}

	[Test]
	public async Task AConfirmationCarriesTheCode()
	{
		var (client, handler) = Create();
		await client.Payments.ConfirmAsync(new LiqPayConfirmRequest { ConfirmToken = "token-1", Otp = "123456" });
		Assert.That((string?)Sent(handler)["otp"], Is.EqualTo("123456"));
		Assert.That((string?)Sent(handler)["confirm_token"], Is.EqualTo("token-1"));

		(client, handler) = Create();
		await client.Payments.ConfirmAsync(new LiqPayConfirmRequest { ConfirmToken = "token-1", CardCvv = "111" });
		Assert.That((string?)Sent(handler)["card_cvv"], Is.EqualTo("111"));

		(client, handler) = Create();
		await client.Payments.ConfirmAsync(new LiqPayConfirmRequest { ConfirmToken = "token-1", Phone = "380991112233" });
		Assert.That((string?)Sent(handler)["phone"], Is.EqualTo("380991112233"));
		Assert.That(Sent(handler).ContainsKey("otp"), Is.False);
	}

	[Test]
	public async Task ATokenCarriesItsExpiryDate()
	{
		var (client, handler) = Create();

		await client.Tokens.CreateUniqueAsync(new LiqPayTokenCreateRequest
		{
			IsDebit = true,
			IsCredit = false,
			ExpiredDate = new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.FromHours(2))
		});

		Assert.That((string?)Sent(handler)["expired_date"], Is.EqualTo("2030-01-02 01:04:05"));
		Assert.That((bool?)Sent(handler)["is_debit"], Is.True);
		Assert.That((bool?)Sent(handler)["is_credit"], Is.False);
	}

	[Test]
	public async Task OptionalParametersAreSentWhenGiven()
	{
		var (client, handler) = Create();

		await client.Payments.SendReceiptAsync(new LiqPayReceiptRequest
			{ OrderId = "order-1", Email = "jane.doe@example.com", PaymentId = 7, Language = "en" });

		var sent = Sent(handler);
		Assert.That((long)sent["payment_id"]!, Is.EqualTo(7));
		Assert.That((string?)sent["language"], Is.EqualTo("en"));
	}

	[Test]
	public async Task TheRegisterAndCompensationsAreAskedAsJson()
	{
		var (client, handler) = Create("{\"result\":\"success\",\"data\":[]}");
		await client.Reports.GetRegisterAsync(new LiqPayRegisterRequest { Date = "2021-11-23" });
		Assert.That((string?)Sent(handler)["format"], Is.EqualTo("json"));

		(client, handler) = Create("{\"result\":\"success\",\"data\":[]}");
		await client.Reports.GetCompensationsAsync(new LiqPayCompensationRequest { Date = "2021-11-23" });
		Assert.That((string?)Sent(handler)["resp_format"], Is.EqualTo("json"));
	}

	[Test]
	public async Task ARequestIsRequired()
	{
		var (client, _) = Create();

		Assert.ThrowsAsync<ArgumentNullException>(async () => await client.Payments.GetStatusAsync(null!));
		Assert.ThrowsAsync<ArgumentNullException>(async () => await client.Reports.GetPaymentsAsync(null!));
		Assert.Throws<ArgumentNullException>(() => client.Checkout.BuildForm(null!));
	}

	[Test]
	public async Task AnswersAreRead()
	{
		var (client, _) = Create("{\"result\":\"success\",\"data\":[{\"compensation_id\":91330,\"create_date\":\"2016-11-15 00:02:14\"}]}");
		var list = await client.Reports.GetCompensationsAsync(new LiqPayCompensationRequest { Date = "2016-11-15" });
		Assert.That(list.Value!.Data![0].CompensationId, Is.EqualTo(91330));
		Assert.That(list.Value.Data[0].CreateDate, Is.EqualTo("2016-11-15 00:02:14"));

		(client, _) = Create("{\"status\":\"success\",\"card_token\":\"t\",\"card_token_info\":{\"tokenSuffix\":\"1234\",\"status\":\"ACTIVE\"},\"brand\":\"x\"}");
		var token = await client.Tokens.CreateAsync(new LiqPayTokenCreateRequest());
		Assert.That(token.Value!.CardTokenInfo!.TokenSuffix, Is.EqualTo("1234"));

		(client, _) = Create("{\"result\":\"success\",\"mcc_codes\":[{\"id\":1,\"mcc_code\":5411,\"parent_id\":2}]}");
		var codes = await client.Partners.ListMccCodesAsync(new LiqPayMccCodesRequest());
		Assert.That(codes.Value!.MccCodes![0].MccCode, Is.EqualTo(5411));
	}
}
