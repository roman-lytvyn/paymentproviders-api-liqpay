namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A line of an invoice.</summary>
public class LiqPayInvoiceGood
{
	public string Name { get; set; } = null!;
	/// <summary>Price.</summary>
	public decimal Amount { get; set; }
	/// <summary>Quantity.</summary>
	public decimal Count { get; set; }
	/// <summary>Unit of measure, see <see cref="Services.InvoicesService.ListUnitsAsync"/>.</summary>
	public string? Unit { get; set; }
}
