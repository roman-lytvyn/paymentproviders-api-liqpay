namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A payment the customer finishes in Privat24 or on LiqPay's page.</summary>
public class LiqPayPreparedPayment : LiqPayResult
{
	/// <summary>LiqPay's payment page.</summary>
	public string? UrlCheckout { get; set; }

	/// <summary>Opens the payment in Privat24.</summary>
	public string? UrlPrivatpay { get; set; }

	/// <summary>A QR code that opens the payment in Privat24.</summary>
	public string? UrlQr { get; set; }
}
