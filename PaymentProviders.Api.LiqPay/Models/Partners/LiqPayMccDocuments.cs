namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The documents a merchant category code requires.</summary>
public class LiqPayMccDocuments : LiqPayResult
{
	public List<LiqPayMccDocument>? ExpectedDocs { get; set; }
}
