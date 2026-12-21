namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Takes the money of a hold.</summary>
public class LiqPayHoldCompletionRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string? SenderEmail { get; set; }
	public LiqPayReceiptData? RroInfo { get; set; }
	public bool? SplitTicketsOnly { get; set; }
}
