namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A merchant category code or a category of codes.</summary>
public class LiqPayMccCode
{
	public long? Id { get; set; }
	public int? MccCode { get; set; }
	public string? Name { get; set; }
	public long? ParentId { get; set; }
}
