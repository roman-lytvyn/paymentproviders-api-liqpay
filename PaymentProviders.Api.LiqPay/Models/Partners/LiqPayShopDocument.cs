namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A document of a store.</summary>
public class LiqPayShopDocument
{
	/// <summary>The file in base64.</summary>
	public string File { get; set; } = null!;
	public long? DocId { get; set; }
	public string Name { get; set; } = null!;
	public string FileName { get; set; } = null!;
}
