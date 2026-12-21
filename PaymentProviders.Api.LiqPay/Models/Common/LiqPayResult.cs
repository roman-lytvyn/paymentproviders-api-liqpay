namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>An answer of LiqPay.</summary>
public class LiqPayResult
{
	/// <summary><c>ok</c> or <c>success</c> when the request is accepted, <c>error</c> otherwise.</summary>
	public string? Result { get; set; }
	/// <summary>See <see cref="LiqPayStatuses"/> for a payment.</summary>
	public string? Status { get; set; }
	public string? ErrCode { get; set; }
	public string? ErrDescription { get; set; }
}
