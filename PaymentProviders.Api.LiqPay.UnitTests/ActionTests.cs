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
		("confirm", c => c.Payments.ConfirmAsync("t")),
		("status", c => c.Payments.GetStatusAsync("order-1")),
		("refund", c => c.Payments.RefundAsync("order-1", 1m)),
		("data", c => c.Payments.AddInfoAsync("order-1", "info")),
		("ticket", c => c.Payments.SendReceiptAsync("order-1", "jane.doe@example.com")),
		("subscribe", c => c.Subscriptions.CreateAsync(new LiqPaySubscriptionRequest())),
		("subscribe_update", c => c.Subscriptions.UpdateAsync(new LiqPaySubscriptionUpdateRequest())),
		("unsubscribe", c => c.Subscriptions.CancelAsync("order-1")),
		("invoice_send", c => c.Invoices.SendAsync(new LiqPayInvoiceRequest())),
		("invoice_cancel", c => c.Invoices.CancelAsync("order-1")),
		("invoice_units_get_list", c => c.Invoices.ListUnitsAsync()),
		("invoice_units_get_list_by_lang", c => c.Invoices.ListUnitsAsync("uk", true)),
		("token_create", c => c.Tokens.CreateAsync(new LiqPayTokenCreateRequest())),
		("token_create_unique", c => c.Tokens.CreateUniqueAsync(new LiqPayTokenCreateRequest())),
		("token_update", c => c.Tokens.UpdateAsync("t", LiqPayTokenActions.Delete)),
		("p2pcredit", c => c.Transfers.PayOutAsync(new LiqPayPayoutRequest())),
		("p2pdebit", c => c.Transfers.DebitCardAsync(new LiqPayCardDebitRequest())),
		("reports", c => c.Reports.GetPaymentsAsync(new LiqPayArchiveRequest())),
		("reports_compensation", c => c.Reports.GetCompensationsAsync("2021-11-23")),
		("reports_compensation", c => c.Reports.GetCompensationAsync(1)),
		("register", c => c.Reports.GetRegisterAsync("2021-11-23")),
		("reports_compensation_file", c => c.Reports.RequestRegisterFileAsync(new LiqPayRegisterFileRequest())),
		("reports_compensation_file_status", c => c.Reports.GetRegisterFileStatusAsync("t")),
		("agent_info_merchant", c => c.Partners.GetStoreAsync("i1")),
		("agent_info_user", c => c.Partners.FindStoreByPhoneAsync("380950000001")),
		("agent_shop_create", c => c.Partners.CreateStoreAsync(new LiqPayShopRequest())),
		("agent_shop_edit", c => c.Partners.UpdateStoreAsync(new LiqPayShopRequest())),
		("agent_shop_register", c => c.Partners.RegisterStoreAsync(new LiqPayShopRequest())),
		("agent_info_mcc_codes", c => c.Partners.ListMccCodesAsync("uk")),
		("agent_info_mcc_docs", c => c.Partners.ListMccDocumentsAsync("5411", "uk"))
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
			SplitRules = new() { new LiqPaySplitRule { PublicKey = "i2", Amount = 2m, CommissionPayer = "sender" } },
			AdditionalParameters = { ["letter_of_credit"] = 1 }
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
		Assert.That((int)sent["letter_of_credit"]!, Is.EqualTo(1));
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
		await client.Payments.ConfirmWithOtpAsync("token-1", "123456");
		Assert.That((string?)Sent(handler)["otp"], Is.EqualTo("123456"));

		(client, handler) = Create();
		await client.Payments.ConfirmWithCvvAsync("token-1", "111");
		Assert.That((string?)Sent(handler)["card_cvv"], Is.EqualTo("111"));
		Assert.That((string?)Sent(handler)["confirm_token"], Is.EqualTo("token-1"));

		(client, handler) = Create();
		await client.Payments.ConfirmWithPhoneAsync("token-1", "380991112233");
		Assert.That((string?)Sent(handler)["phone"], Is.EqualTo("380991112233"));
		Assert.That((string?)Sent(handler)["confirm_token"], Is.EqualTo("token-1"));
		Assert.Throws<ArgumentException>(() => client.Payments.ConfirmWithPhoneAsync("token-1", " "));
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

		await client.Payments.SendReceiptAsync("order-1", "jane.doe@example.com", 7, "en");

		var sent = Sent(handler);
		Assert.That((long)sent["payment_id"]!, Is.EqualTo(7));
		Assert.That((string?)sent["language"], Is.EqualTo("en"));
	}

	[Test]
	public async Task AnyActionCanBeSent()
	{
		var (client, handler) = Create("{\"result\":\"success\",\"data\":[]}");

		var response = await client.Requests.SendAsync("register", new Dictionary<string, dynamic> { ["date"] = "2021-11-23", ["format"] = "xml" });

		Assert.That(response.IsSuccess, Is.True);
		Assert.That((string?)Sent(handler)["format"], Is.EqualTo("xml"));
		Assert.Throws<ArgumentException>(() => client.Requests.SendAsync(" ").GetAwaiter().GetResult());
	}

	[Test]
	public void RequiredValuesAreChecked()
	{
		var (client, _) = Create();

		Assert.Throws<ArgumentException>(() => client.Payments.GetStatusAsync(""));
		Assert.Throws<ArgumentException>(() => client.Payments.ConfirmAsync(" "));
		Assert.Throws<ArgumentNullException>(() => client.Reports.GetPaymentsAsync(null!));
		Assert.Throws<ArgumentNullException>(() => client.Checkout.CreateForm(null!));
	}

	[Test]
	public async Task AnswersAreRead()
	{
		var (client, _) = Create("{\"result\":\"success\",\"data\":[{\"compensation_id\":91330,\"create_date\":\"2016-11-15 00:02:14\"}]}");
		var list = await client.Reports.GetCompensationsAsync("2016-11-15");
		Assert.That((long)list.Value!.Data![0]["compensation_id"]!, Is.EqualTo(91330));
		Assert.That((string?)list.Value.Data[0]["create_date"], Is.EqualTo("2016-11-15 00:02:14"));

		(client, _) = Create("{\"status\":\"success\",\"card_token\":\"t\",\"card_token_info\":{\"tokenSuffix\":\"1234\",\"status\":\"ACTIVE\"},\"brand\":\"x\"}");
		var token = await client.Tokens.CreateAsync(new LiqPayTokenCreateRequest());
		Assert.That(token.Value!.CardTokenInfo!.TokenSuffix, Is.EqualTo("1234"));
		Assert.That((string?)token.Value.AdditionalParameters["brand"], Is.EqualTo("x"));

		(client, _) = Create("{\"result\":\"success\",\"mcc_codes\":[{\"id\":1,\"mcc_code\":5411,\"parent_id\":2}]}");
		var codes = await client.Partners.ListMccCodesAsync();
		Assert.That(codes.Value!.MccCodes![0].MccCode, Is.EqualTo(5411));
	}
}
