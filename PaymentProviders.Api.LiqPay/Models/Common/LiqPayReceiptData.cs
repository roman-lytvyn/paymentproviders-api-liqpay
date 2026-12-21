namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Data of the fiscal receipt.</summary>
public class LiqPayReceiptData
{
	public List<LiqPayReceiptItem>? Items { get; set; }

	/// <summary>Where to send the receipt.</summary>
	public List<string>? DeliveryEmails { get; set; }
}
