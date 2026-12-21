namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The result of a refund.</summary>
public class LiqPayRefund : LiqPayResult
{
	public string? Action { get; set; }
	public long? PaymentId { get; set; }
	public bool? WaitAmount { get; set; }
}
