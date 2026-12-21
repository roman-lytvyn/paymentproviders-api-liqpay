namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A request that takes money for an order.</summary>
public abstract class LiqPayChargeRequest : LiqPaySenderRequest
{
	public decimal Amount { get; set; }

	/// <summary>See <see cref="LiqPayCurrencies"/>.</summary>
	public string Currency { get; set; } = null!;

	/// <summary>What the payment is for.</summary>
	public string Description { get; set; } = null!;

	/// <summary>Address LiqPay posts the status of the payment to, see <see cref="Webhooks.LiqPayCallbacks"/>.</summary>
	public string? ServerUrl { get; set; }

	/// <summary>Your id of the customer, up to 100 characters.</summary>
	public string? Customer { get; set; }

	/// <summary>Travel details of the purchase, such as an air ticket.</summary>
	public LiqPayDetailAddenda? Dae { get; set; }

	public string? ProductCategory { get; set; }
	public string? ProductDescription { get; set; }
	public string? ProductName { get; set; }
	public string? ProductUrl { get; set; }

	/// <summary>Divides the money between up to five stores.</summary>
	public List<LiqPaySplitRule>? SplitRules { get; set; }

	/// <summary>Keeps <see cref="SplitRules"/> on the receipt only, without dividing the money.</summary>
	public bool? SplitTicketsOnly { get; set; }

	/// <summary>Data of the fiscal receipt.</summary>
	public LiqPayReceiptData? RroInfo { get; set; }
}
