namespace PaymentProviders.Api.LiqPay;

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
