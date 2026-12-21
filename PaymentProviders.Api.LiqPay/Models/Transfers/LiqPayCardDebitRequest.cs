using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A transfer from a card. Name the card or its token.</summary>
public class LiqPayCardDebitRequest : LiqPaySenderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string Phone { get; set; } = null!;
	public string? Card { get; set; }
	public string? CardExpMonth { get; set; }
	public string? CardExpYear { get; set; }
	public string? CardCvv { get; set; }
	public string? CardToken { get; set; }
	public string? Prepare { get; set; }
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }
	public string? ResultUrl { get; set; }
	public string? ServerUrl { get; set; }
	/// <summary><c>1</c> turns the test mode on.</summary>
	public string? Sandbox { get; set; }
	public string? MpiEci { get; set; }
	public string? MpiCres { get; set; }
}
