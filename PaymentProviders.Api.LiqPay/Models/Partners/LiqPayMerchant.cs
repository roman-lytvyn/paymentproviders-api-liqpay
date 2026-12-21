namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A store of a company, as seen by an agent.</summary>
public class LiqPayMerchant : LiqPayResult
{
	public string? PublicKey { get; set; }
	public string? Name { get; set; }
	public string? CompanyName { get; set; }
	public string? Description { get; set; }
	public string? Email { get; set; }
	public string? Phone { get; set; }
	public string? PublicPhone { get; set; }
	public string? Url { get; set; }
	public string? Logo { get; set; }
	public string? Category { get; set; }
	public string? Mcc { get; set; }
	public string? Mfo { get; set; }
	public string? Okpo { get; set; }
	public string? Role { get; set; }
	public string? Blocked { get; set; }
	public string? StatusDescription { get; set; }
	public string? RefundNumber { get; set; }
	public string? RefundWay { get; set; }
	public string? CreateDate { get; set; }
	public string? UpdateDate { get; set; }
	public string? Link { get; set; }
}
