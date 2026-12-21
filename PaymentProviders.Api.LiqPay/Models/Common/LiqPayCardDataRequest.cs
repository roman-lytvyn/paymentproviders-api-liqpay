namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A request that may carry card data. Handling card data needs a PCI DSS certificate.</summary>
public abstract class LiqPayCardDataRequest : LiqPayChargeRequest
{
	/// <summary>Number of the card.</summary>
	public string? Card { get; set; }
	/// <summary>Two digits, such as <c>08</c>.</summary>
	public string? CardExpMonth { get; set; }
	/// <summary>Two digits, such as <c>30</c>.</summary>
	public string? CardExpYear { get; set; }
	public string? CardCvv { get; set; }
}
