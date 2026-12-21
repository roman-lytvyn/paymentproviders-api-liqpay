namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A required document.</summary>
public class LiqPayMccDocument
{
	public long? DocId { get; set; }
	public string? DocType { get; set; }
	public string? Name { get; set; }
	public string? Description { get; set; }
	public List<LiqPayMccDocument>? AltDocs { get; set; }
}
