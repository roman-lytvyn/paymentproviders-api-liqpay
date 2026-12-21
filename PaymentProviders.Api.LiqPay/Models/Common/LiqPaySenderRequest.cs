namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The sender of the money.</summary>
public abstract class LiqPaySenderRequest : LiqPayOrderRequest
{
	public string? SenderFirstName { get; set; }
	public string? SenderLastName { get; set; }
	public string? SenderEmail { get; set; }
	/// <summary>Numeric ISO 3166-1 code of the country.</summary>
	public string? SenderCountryCode { get; set; }
	public string? SenderState { get; set; }
	public string? SenderCity { get; set; }
	public string? SenderAddress { get; set; }
	public string? SenderPostalCode { get; set; }
	public string? SenderShippingState { get; set; }
}
