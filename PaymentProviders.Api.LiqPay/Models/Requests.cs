using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A payment on LiqPay's page.</summary>
public class LiqPayCheckoutRequest : LiqPayChargeRequest
{
	/// <summary>See <see cref="LiqPayActions"/>.</summary>
	[JsonIgnore]
	public string Action { get; set; } = LiqPayActions.Pay;

	/// <summary>Address the customer returns to, up to 510 characters.</summary>
	public string? ResultUrl { get; set; }

	/// <summary>Until when the customer can pay.</summary>
	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }

	/// <summary>Ways to pay shown on the page, comma separated, see <see cref="LiqPayPayTypes"/>.</summary>
	public string? Paytypes { get; set; }

	/// <summary><c>Y</c> asks for a verification code in the callback.</summary>
	[JsonProperty("verifycode")]
	public string? VerifyCode { get; set; }

	/// <summary><c>1</c> makes a regular payment.</summary>
	public string? Subscribe { get; set; }

	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? SubscribeDateStart { get; set; }

	/// <summary>See <see cref="LiqPayPeriodicities"/>.</summary>
	public string? SubscribePeriodicity { get; set; }

	/// <summary><c>1</c> asks for a card token in the callback.</summary>
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }

	/// <summary>Id of the customer for one click payment with Masterpass.</summary>
	public string? CustomerUserId { get; set; }
}

/// <summary>A payment or hold made from your server with a card or a wallet token.</summary>
public class LiqPayCardPaymentRequest : LiqPayCardDataRequest
{
	/// <summary>IP address of the customer.</summary>
	public string? Ip { get; set; }

	/// <summary>Phone of the payer, which receives the one time password.</summary>
	public string? Phone { get; set; }

	/// <summary>Kind of wallet token, see <see cref="LiqPayWalletTypes"/>.</summary>
	[JsonProperty("paytype")]
	public string? PayType { get; set; }

	public string? ApayToken { get; set; }
	public string? GpayToken { get; set; }

	/// <summary>Cryptogram of a decrypted token.</summary>
	public string? Tavv { get; set; }

	/// <summary>Id of the original transaction, for recurring Visa token payments.</summary>
	public string? Tid { get; set; }

	/// <summary>Electronic commerce indicator.</summary>
	public string? Eci { get; set; }

	/// <summary>3-D Secure cryptogram.</summary>
	public string? Cavv { get; set; }

	/// <summary>3-D Secure version.</summary>
	public string? Tdsv { get; set; }

	[JsonProperty("dsTransID")]
	public string? DsTransId { get; set; }

	/// <summary>The <c>cres</c> of a passed 3-D Secure 2.0 check.</summary>
	public string? Cres { get; set; }

	/// <summary>The <c>PaRes</c> of a passed 3-D Secure 1.0 check.</summary>
	public string? MpiPares { get; set; }

	/// <summary>The <c>MD</c> of a passed 3-D Secure 1.0 check.</summary>
	public string? MpiMd { get; set; }

	/// <summary><c>1</c> checks the payment without taking money; <c>tariffs</c> answers with the fees.</summary>
	public string? Prepare { get; set; }

	/// <summary><c>1</c> asks for a card token in the callback.</summary>
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }

	/// <summary>The payment runs without the customer.</summary>
	public bool? IsRecurring { get; set; }

	public string? ResultUrl { get; set; }
}

/// <summary>A payment with a card token.</summary>
public class LiqPayTokenPaymentRequest : LiqPayChargeRequest
{
	public string CardToken { get; set; } = null!;
	public string? Ip { get; set; }
	public string? Phone { get; set; }
	public string? Prepare { get; set; }
	/// <summary>The payment runs without the customer.</summary>
	public bool? IsRecurring { get; set; }
}

/// <summary>A cash payment at a terminal, or a payment by QR code.</summary>
public class LiqPayCodePaymentRequest : LiqPayChargeRequest
{
	public string? Ip { get; set; }
	public string? Phone { get; set; }
	public string? Prepare { get; set; }

	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }

	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }
}

/// <summary>A QR code that can be printed and paid.</summary>
public class LiqPayStaticQrRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string? ServerUrl { get; set; }

	/// <summary>Until when the code can be paid.</summary>
	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? FinalDate { get; set; }
}

/// <summary>A payment the customer finishes in Privat24.</summary>
public class LiqPayPrepareRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	/// <summary>See <see cref="LiqPayActions"/>.</summary>
	public string? ActionPayment { get; set; }
	public string? ResultUrl { get; set; }
}

/// <summary>Takes the money of a hold.</summary>
public class LiqPayHoldCompletionRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string? SenderEmail { get; set; }
	public LiqPayReceiptData? RroInfo { get; set; }
	public bool? SplitTicketsOnly { get; set; }
}

/// <summary>The card check that runs before a payment with 3-D Secure.</summary>
public class LiqPayMpiRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string Card { get; set; } = null!;
	public string CardExpMonth { get; set; } = null!;
	public string CardExpYear { get; set; } = null!;
	public string CardCvv { get; set; } = null!;
	public string Ip { get; set; } = null!;
	public string Email { get; set; } = null!;
	public string? ActionPayment { get; set; }

	/// <summary>Browser data of 3-D Secure 2.0.</summary>
	[JsonProperty("threeDSInfo")]
	public LiqPayThreeDsInfo? ThreeDsInfo { get; set; }
}

/// <summary>Browser data of 3-D Secure 2.0.</summary>
public class LiqPayThreeDsInfo
{
	/// <summary>Address that receives the <c>cres</c> of the issuer.</summary>
	[JsonProperty("notificationURL")]
	public string NotificationUrl { get; set; } = null!;
	[JsonProperty("threeDSRequestorURL")]
	public string RequestorUrl { get; set; } = null!;
	[JsonProperty("browserAcceptHeader")]
	public string BrowserAcceptHeader { get; set; } = null!;
	[JsonProperty("browserUserAgent")]
	public string BrowserUserAgent { get; set; } = null!;
	[JsonProperty("browserLanguage")]
	public string BrowserLanguage { get; set; } = null!;
	[JsonProperty("browserColorDepth")]
	public string BrowserColorDepth { get; set; } = null!;
	[JsonProperty("browserScreenHeight")]
	public string BrowserScreenHeight { get; set; } = null!;
	[JsonProperty("browserScreenWidth")]
	public string BrowserScreenWidth { get; set; } = null!;
	[JsonProperty("browserTZ")]
	public string BrowserTimeZone { get; set; } = null!;
	[JsonProperty("browserJavaEnabled")]
	public bool? BrowserJavaEnabled { get; set; }
	[JsonProperty("browserJavascriptEnabled")]
	public bool? BrowserJavascriptEnabled { get; set; }
}

/// <summary>Checks a card without a payment.</summary>
public class LiqPayCardVerificationRequest : LiqPayOrderRequest
{
	public string Description { get; set; } = null!;
	public string Card { get; set; } = null!;
	public string CardExpMonth { get; set; } = null!;
	public string CardExpYear { get; set; } = null!;
	public string CardCvv { get; set; } = null!;
	public string Ip { get; set; } = null!;
	[JsonProperty("verifycode")]
	public string? VerifyCode { get; set; }
}

/// <summary>A regular payment started from your server.</summary>
public class LiqPaySubscriptionRequest : LiqPayCardDataRequest
{
	public string? Ip { get; set; }
	public string? Phone { get; set; }
	public string? Prepare { get; set; }
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }
	public bool? IsRecurring { get; set; }

	/// <summary><c>1</c> makes a regular payment.</summary>
	public string Subscribe { get; set; } = "1";

	/// <summary>The first payment; a date in the past starts the subscription at once.</summary>
	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? SubscribeDateStart { get; set; }

	/// <summary>See <see cref="LiqPayPeriodicities"/>.</summary>
	public string SubscribePeriodicity { get; set; } = null!;
}

/// <summary>Changes a regular payment.</summary>
public class LiqPaySubscriptionUpdateRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
}

/// <summary>An invoice sent by e-mail or to the Privat24 app. Either <see cref="Email"/> or <see cref="Phone"/> is needed.</summary>
public class LiqPayInvoiceRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string? Email { get; set; }
	public string? Phone { get; set; }
	/// <summary>See <see cref="LiqPayActions"/>.</summary>
	public string? ActionPayment { get; set; }

	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }

	public List<LiqPayInvoiceGood>? Goods { get; set; }
	public string? ResultUrl { get; set; }
	public string? ServerUrl { get; set; }
	public LiqPayReceiptData? RroInfo { get; set; }
}

/// <summary>A line of an invoice.</summary>
public class LiqPayInvoiceGood
{
	public string Name { get; set; } = null!;
	/// <summary>Price.</summary>
	public decimal Amount { get; set; }
	/// <summary>Quantity.</summary>
	public decimal Count { get; set; }
	/// <summary>Unit of measure, see <see cref="Services.InvoicesService.ListUnitsAsync"/>.</summary>
	public string? Unit { get; set; }
}
