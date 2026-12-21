namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A register file that is prepared.</summary>
public class LiqPayRegisterFile : LiqPayResult
{
	public string? RegisterToken { get; set; }
}
