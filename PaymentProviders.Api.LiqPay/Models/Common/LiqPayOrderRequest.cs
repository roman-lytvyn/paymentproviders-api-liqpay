namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A request about one order of the store.</summary>
public class LiqPayOrderRequest : LiqPayRequest
{
	/// <summary>Your unique id of the purchase, up to 255 characters.</summary>
	public string OrderId { get; set; } = null!;
}
