namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A card token.</summary>
public class LiqPayCardToken : LiqPayResult
{
	public string? CardToken { get; set; }
	/// <summary>The token of the payment system.</summary>
	public LiqPayNetworkToken? CardTokenInfo { get; set; }
	public string? Decision { get; set; }
}
