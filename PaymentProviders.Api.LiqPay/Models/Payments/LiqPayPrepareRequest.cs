namespace PaymentProviders.Api.LiqPay.Models;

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
