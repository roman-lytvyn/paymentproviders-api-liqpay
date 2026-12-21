namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A product on a fiscal receipt.</summary>
public class LiqPayReceiptItem
{
	/// <summary>Id of the product in the LiqPay cabinet.</summary>
	public long Id { get; set; }
	/// <summary>Quantity.</summary>
	public decimal Amount { get; set; }
	/// <summary>Price of one unit.</summary>
	public decimal Price { get; set; }
	/// <summary>Quantity times price.</summary>
	public decimal Cost { get; set; }
}
