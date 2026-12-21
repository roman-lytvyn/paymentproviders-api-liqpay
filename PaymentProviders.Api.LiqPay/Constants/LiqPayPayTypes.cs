namespace PaymentProviders.Api.LiqPay;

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
