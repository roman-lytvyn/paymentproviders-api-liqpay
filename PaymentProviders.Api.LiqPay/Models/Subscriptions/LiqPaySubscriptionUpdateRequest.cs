namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Changes a regular payment.</summary>
public class LiqPaySubscriptionUpdateRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
}
