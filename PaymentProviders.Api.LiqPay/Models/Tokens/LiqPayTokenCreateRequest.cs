using Newtonsoft.Json;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Creates a token of a card.</summary>
public class LiqPayTokenCreateRequest : LiqPayRequest
{
	/// <summary>The token is used to take money.</summary>
	public bool IsDebit { get; set; }
	/// <summary>The token is used to pay money out to the card.</summary>
	public bool IsCredit { get; set; }
	/// <summary>Your id of the customer.</summary>
	/// <summary>When the token stops working; required by <c>token_create_unique</c>.</summary>
	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }
	public string? Customer { get; set; }
	public string? Card { get; set; }
	public string? CardExpMonth { get; set; }
	public string? CardExpYear { get; set; }
	public string? CardCvv { get; set; }
	/// <summary>Id of a card tokenised from a bank application.</summary>
	[JsonProperty("pushAccountReceipt")]
	public string? PushAccountReceipt { get; set; }
	/// <summary>Encrypted card data for a payment system token.</summary>
	[JsonProperty("pushdata")]
	public string? PushData { get; set; }
}
