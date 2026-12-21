namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The merchant category codes.</summary>
public class LiqPayMccCodes : LiqPayResult
{
	public List<LiqPayMccCode>? MccCodes { get; set; }
}
