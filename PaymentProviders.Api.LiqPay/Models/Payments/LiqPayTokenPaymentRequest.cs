namespace PaymentProviders.Api.LiqPay.Models;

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
