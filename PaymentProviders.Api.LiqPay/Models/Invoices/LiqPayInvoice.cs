namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>An invoice.</summary>
public class LiqPayInvoice : LiqPayResult
{
	public long? Id { get; set; }
	public long? InvoiceId { get; set; }
	public string? Action { get; set; }
	public string? OrderId { get; set; }
	public decimal? Amount { get; set; }
	public string? Currency { get; set; }
	public string? Description { get; set; }
	/// <summary>Link to the invoice.</summary>
	public string? Href { get; set; }
	public string? ReceiverType { get; set; }
	public string? ReceiverValue { get; set; }
	public string? Token { get; set; }
}
