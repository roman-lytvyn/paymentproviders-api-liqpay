namespace PaymentProviders.Api.LiqPay;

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
