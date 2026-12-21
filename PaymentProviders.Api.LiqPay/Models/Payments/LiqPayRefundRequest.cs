namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Returns money of a payment to the payer.</summary>
public class LiqPayRefundRequest : LiqPayOrderRequest
{
	/// <summary>The amount to return; at most what is left of the payment.</summary>
	public decimal Amount { get; set; }
}
