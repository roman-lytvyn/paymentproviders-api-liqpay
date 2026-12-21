namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Lists the documents a merchant category code requires.</summary>
public class LiqPayMccDocumentsRequest : LiqPayRequest
{
	public string MccCode { get; set; } = null!;
}
