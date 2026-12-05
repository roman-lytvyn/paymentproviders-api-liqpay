namespace PaymentProviders.Api.LiqPay;

/// <summary>Types of a payment, sent as <c>action</c>.</summary>
public static class LiqPayActions
{
	public const string Pay = "pay";
	/// <summary>Blocks the money until <c>hold_completion</c>.</summary>
	public const string Hold = "hold";
	public const string Subscribe = "subscribe";
	/// <summary>Donation.</summary>
	public const string PayDonate = "paydonate";
}

/// <summary>Currencies LiqPay accepts by default; others can be enabled for a company on request.</summary>
public static class LiqPayCurrencies
{
	public const string Uah = "UAH";
	public const string Usd = "USD";
	public const string Eur = "EUR";
}

/// <summary>Statuses of a payment.</summary>
public static class LiqPayStatuses
{
	// Final statuses.
	public const string Success = "success";
	public const string Failure = "failure";
	public const string Error = "error";
	public const string Reversed = "reversed";
	public const string Subscribed = "subscribed";
	public const string Unsubscribed = "unsubscribed";

	// The payment needs a confirmation.
	public const string ThreeDsVerify = "3ds_verify";
	public const string CaptchaVerify = "captcha_verify";
	public const string CvvVerify = "cvv_verify";
	public const string IvrVerify = "ivr_verify";
	public const string OtpVerify = "otp_verify";
	public const string PasswordVerify = "password_verify";
	public const string PhoneVerify = "phone_verify";
	public const string PinVerify = "pin_verify";
	public const string SenderAppVerify = "senderapp_verify";
	public const string WaitQr = "wait_qr";
	public const string WaitSender = "wait_sender";

	// Other statuses.
	public const string CashWait = "cash_wait";
	public const string HoldWait = "hold_wait";
	public const string InvoiceWait = "invoice_wait";
	public const string Prepared = "prepared";
	public const string Processing = "processing";
	/// <summary>The money is taken, but the store is not verified yet.</summary>
	public const string WaitAccept = "wait_accept";
	public const string WaitCard = "wait_card";
	public const string WaitCompensation = "wait_compensation";
	public const string WaitLc = "wait_lc";
	public const string WaitReserve = "wait_reserve";
	public const string WaitSecure = "wait_secure";
}

/// <summary>Ways to pay offered on the payment page, sent comma separated as <c>paytypes</c>.</summary>
public static class LiqPayPayTypes
{
	public const string ApplePay = "apay";
	public const string GooglePay = "gpay";
	public const string Card = "card";
	public const string Privat24 = "privat24";
	/// <summary>Instalments.</summary>
	public const string MomentPart = "moment_part";
	/// <summary>Payment in parts.</summary>
	public const string PayPart = "paypart";
	public const string Cash = "cash";
	public const string Invoice = "invoice";
	public const string Qr = "qr";
}

/// <summary>Kinds of wallet token, sent as <c>paytype</c> of a card payment or hold.</summary>
public static class LiqPayWalletTypes
{
	/// <summary>Encrypted Apple Pay token, sent in <c>apay_token</c>.</summary>
	public const string ApplePay = "apay";
	/// <summary>Encrypted Google Pay token, sent in <c>gpay_token</c>.</summary>
	public const string GooglePay = "gpay";
	/// <summary>Decrypted Apple Pay token with its cryptogram.</summary>
	public const string ApplePayDecrypted = "apay_tavv";
	/// <summary>Decrypted Google Pay token with its cryptogram.</summary>
	public const string GooglePayDecrypted = "gpay_tavv";
}

/// <summary>How often a regular payment is taken.</summary>
public static class LiqPayPeriodicities
{
	public const string Day = "day";
	public const string Week = "week";
	public const string Month = "month";
	public const string Year = "year";
}

/// <summary>Formats of an archive or register.</summary>
public static class LiqPayFormats
{
	public const string Json = "json";
	public const string Csv = "csv";
	public const string Xml = "xml";
}

/// <summary>What <c>token_update</c> does with a token.</summary>
public static class LiqPayTokenActions
{
	public const string Suspend = "SUSPEND";
	public const string Unsuspend = "UNSUSPEND";
	public const string Delete = "DELETE";
}
