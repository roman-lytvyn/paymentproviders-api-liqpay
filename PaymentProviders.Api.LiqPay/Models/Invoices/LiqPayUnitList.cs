namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The units of measure of invoice lines.</summary>
public class LiqPayUnitList : LiqPayResult
{
	public List<LiqPayUnit>? Units { get; set; }
}
