namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Sends the receipt of a payment by e-mail.</summary>
public class LiqPayReceiptRequest : LiqPayOrderRequest
{
	/// <summary>Where to send the receipt.</summary>
	public string Email { get; set; } = null!;

	/// <summary>Id of one payment of the order.</summary>
	public long? PaymentId { get; set; }
}
