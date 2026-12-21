namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The share of one store in a split payment.</summary>
public class LiqPaySplitRule
{
	/// <summary>Public key of the store that receives the share.</summary>
	public string PublicKey { get; set; } = null!;
	public decimal Amount { get; set; }
	/// <summary>Who pays the commission: <c>sender</c> or <c>receiver</c>.</summary>
	public string? CommissionPayer { get; set; }
	public string? ServerUrl { get; set; }
	public LiqPayReceiptData? RroInfo { get; set; }
}
