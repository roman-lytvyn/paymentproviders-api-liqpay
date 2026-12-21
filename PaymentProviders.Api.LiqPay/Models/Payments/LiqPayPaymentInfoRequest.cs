namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Adds information to a payment.</summary>
public class LiqPayPaymentInfoRequest : LiqPayOrderRequest
{
	public string Info { get; set; } = null!;
}
