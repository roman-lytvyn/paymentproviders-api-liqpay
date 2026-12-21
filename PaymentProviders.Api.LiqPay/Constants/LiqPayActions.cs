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
