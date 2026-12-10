using System.Text;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Transport;
using PaymentProviders.Api.LiqPay.Webhooks;

namespace PaymentProviders.Api.LiqPay.UnitTests;

public class CallbackTests
{
	private const string PublicKey = "sandbox_test_public";
	private const string PrivateKey = "sandbox_test_private";

	private const string PaymentJson = """
		{"result":"ok","payment_id":2969144528,"action":"pay","status":"success","version":7,"type":"buy","paytype":"card",
		"public_key":"sandbox_test_public","acq_id":414963,"order_id":"order-1","liqpay_order_id":"ABC1796938718771942",
		"description":"Order 1","sender_card_mask2":"424242*42","sender_card_bank":"Test","sender_card_type":"visa",
		"sender_card_country":804,"ip":"203.0.113.10","amount":1.5,"currency":"UAH","sender_commission":0.0,
		"receiver_commission":0.03,"agent_commission":0.0,"amount_debit":1.5,"amount_credit":1.5,"commission_debit":0.0,
		"commission_credit":0.03,"currency_debit":"UAH","currency_credit":"UAH","sender_bonus":0.0,"amount_bonus":0.0,
		"mpi_eci":"7","is_3ds":false,"create_date":1796938718771,"end_date":1796938718900,"transaction_id":2969144528,
		"code":null,"customer":"jane.doe"}
		""";

	private static readonly LiqPayCallbacks Callbacks = new(PublicKey, PrivateKey);

	private static string Encode(string json) => Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

	private static string Sign(string data, string key = PrivateKey) => LiqPaySignature.Sign(key, data);

	[Test]
	public void AnUntouchedCallbackIsVerified()
	{
		var data = Encode(PaymentJson);

		Assert.That(Callbacks.Verify(data, Sign(data)), Is.True);
	}

	[Test]
	public void ACallbackSignedWithAnotherKeyIsRefused()
	{
		var data = Encode(PaymentJson);

		Assert.That(Callbacks.Verify(data, Sign(data, "another_private")), Is.False);
	}

	[Test]
	public void ACallbackWhoseDataWasChangedIsRefused()
	{
		var data = Encode(PaymentJson);
		var changed = Encode(PaymentJson.Replace("\"amount\":1.5", "\"amount\":0.01"));

		Assert.That(Callbacks.Verify(changed, Sign(data)), Is.False);
	}

	[Test]
	public void ACallbackForAnotherStoreIsRefusedEvenWhenSigned()
	{
		var data = Encode(PaymentJson.Replace(PublicKey, "sandbox_other_store"));

		Assert.That(Callbacks.Verify(data, Sign(data)), Is.False);
	}

	[Test]
	public void ACallbackWithoutAPublicKeyIsRefused()
	{
		var data = Encode("{\"status\":\"success\"}");

		Assert.That(Callbacks.Verify(data, Sign(data)), Is.False);
	}

	[TestCase(null)]
	[TestCase("")]
	[TestCase("a signature of the wrong length")]
	public void AMissingOrMalformedSignatureIsRefused(string? signature)
	{
		var data = Encode(PaymentJson);

		Assert.That(Callbacks.Verify(data, signature), Is.False);
	}

	[TestCase(null)]
	[TestCase("")]
	public void MissingDataIsRefused(string? data) =>
		Assert.That(Callbacks.Verify(data, Sign(data ?? "")), Is.False);

	[TestCase("not base64 !!")]
	[TestCase("bm90IGpzb24=")]
	[TestCase("W10=")]
	public void DataThatIsNotAJsonObjectIsRefusedEvenWhenSigned(string data) =>
		Assert.That(Callbacks.Verify(data, Sign(data)), Is.False);

	[Test]
	public void ASignatureWithTheCasesChangedIsRefused()
	{
		var data = Encode(PaymentJson);
		var signature = Sign(data);
		var swapped = new string(signature.Select(c => char.IsLetter(c) ? (char.IsUpper(c) ? char.ToLowerInvariant(c) : char.ToUpperInvariant(c)) : c).ToArray());

		Assert.That(Callbacks.Verify(data, swapped), Is.False);
	}

	[Test]
	public void ThePaymentOfACallbackIsRead()
	{
		var payment = LiqPayCallbacks.Parse(Encode(PaymentJson));

		Assert.That(payment.OrderId, Is.EqualTo("order-1"));
		Assert.That(payment.Status, Is.EqualTo(LiqPayStatuses.Success));
		Assert.That(payment.PaymentId, Is.EqualTo(2969144528));
		Assert.That(payment.TransactionId, Is.EqualTo(2969144528));
		Assert.That(payment.Amount, Is.EqualTo(1.5m));
		Assert.That(payment.ReceiverCommission, Is.EqualTo(0.03m));
		Assert.That(payment.Currency, Is.EqualTo(LiqPayCurrencies.Uah));
		Assert.That(payment.PayType, Is.EqualTo("card"));
		Assert.That(payment.PublicKey, Is.EqualTo(PublicKey));
		Assert.That(payment.SenderCardMask, Is.EqualTo("424242*42"));
		Assert.That(payment.SenderCardCountry, Is.EqualTo("804"));
		Assert.That(payment.Is3Ds, Is.False);
		Assert.That(payment.CreateDate, Is.EqualTo("1796938718771"));
		Assert.That(payment.Customer, Is.EqualTo("jane.doe"));
		Assert.That(payment.Version, Is.EqualTo(7));
	}

	[Test]
	public void AFailedPaymentCarriesItsError()
	{
		var payment = LiqPayCallbacks.Parse(Encode("{\"status\":\"failure\",\"err_code\":\"limit\",\"err_description\":\"Limit exceeded\",\"order_id\":\"o\",\"amount\":10}"));

		Assert.That(payment.Status, Is.EqualTo(LiqPayStatuses.Failure));
		Assert.That(payment.ErrCode, Is.EqualTo("limit"));
		Assert.That(payment.ErrDescription, Is.EqualTo("Limit exceeded"));
	}

	[Test]
	public void FieldsWithoutAPropertyAreKept()
	{
		var payment = LiqPayCallbacks.Parse(Encode("{\"status\":\"success\",\"new_field\":\"x\",\"confirm_otp_length\":6}"));

		Assert.That((string?)payment.AdditionalParameters["new_field"], Is.EqualTo("x"));
		Assert.That((int)payment.AdditionalParameters["confirm_otp_length"], Is.EqualTo(6));
	}

	[Test]
	public void AnAmountKeepsItsDecimalPlaces()
	{
		var payment = LiqPayCallbacks.Parse(Encode("{\"amount\":0.1,\"refund_amount\":1234567.89}"));

		Assert.That(payment.Amount, Is.EqualTo(0.1m));
		Assert.That(payment.RefundAmount, Is.EqualTo(1234567.89m));
	}

	[Test]
	public void UnicodeInTheDataSurvives()
	{
		var payment = LiqPayCallbacks.Parse(Encode("{\"description\":\"Замовлення №1\",\"status\":\"success\"}"));

		Assert.That(payment.Description, Is.EqualTo("Замовлення №1"));
	}

	[TestCase("not base64 !!")]
	[TestCase("bm90IGpzb24=")]
	[TestCase("W10=")]
	[TestCase("")]
	public void DataThatHoldsNoPaymentIsAnError(string data) =>
		Assert.Throws<ArgumentException>(() => LiqPayCallbacks.Parse(data));

	[Test]
	public void AFormPostedByLiqPayIsVerifiedAndRead()
	{
		var data = Encode(PaymentJson);
		var body = $"data={Uri.EscapeDataString(data)}&signature={Uri.EscapeDataString(Sign(data))}";

		var form = body.Split('&').Select(pair => pair.Split('=', 2))
			.ToDictionary(pair => pair[0], pair => Uri.UnescapeDataString(pair[1]));

		Assert.That(Callbacks.Verify(form["data"], form["signature"]), Is.True);
		Assert.That(LiqPayCallbacks.Parse(form["data"]).OrderId, Is.EqualTo("order-1"));
	}

	[Test]
	public void TheKeysAreRequired()
	{
		Assert.Throws<ArgumentException>(() => new LiqPayCallbacks("", PrivateKey));
		Assert.Throws<ArgumentException>(() => new LiqPayCallbacks(PublicKey, " "));
	}

	[Test]
	public void ACallbackSignedByTheClientTransportIsVerified()
	{
		var (data, signature) = new LiqPayTransport(new LiqPayApiSettings { PublicKey = PublicKey, PrivateKey = PrivateKey }, new HttpClient())
			.Pack("pay", new JObject());

		Assert.That(Callbacks.Verify(data, signature), Is.True);
	}
}
