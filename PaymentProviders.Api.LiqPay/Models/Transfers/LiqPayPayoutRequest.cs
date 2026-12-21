namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A payout. Name one receiver: a card, a card token or a bank account.</summary>
public class LiqPayPayoutRequest : LiqPaySenderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string Ip { get; set; } = null!;
	public string? ServerUrl { get; set; }
	public string? ReceiverCard { get; set; }
	public string? ReceiverCardToken { get; set; }
	public string? ReceiverAccount { get; set; }
	public string? ReceiverMfo { get; set; }
	public string? ReceiverOkpo { get; set; }
	public string? ReceiverCompany { get; set; }
	public string? ReceiverFirstName { get; set; }
	public string? ReceiverLastName { get; set; }
	public string? Taxed { get; set; }
	public string? Customer { get; set; }
	public string? Info { get; set; }
}
