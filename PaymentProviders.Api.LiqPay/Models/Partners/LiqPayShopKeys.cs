namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The keys and state of a store an agent created or changed.</summary>
public class LiqPayShopKeys : LiqPayResult
{
	public string? PublicKey { get; set; }
	public string? PrivateKey { get; set; }
	/// <summary>State of a registration; <c>5</c> is an activated company.</summary>
	public int? ActivationStatus { get; set; }
	public string? Description { get; set; }
}
