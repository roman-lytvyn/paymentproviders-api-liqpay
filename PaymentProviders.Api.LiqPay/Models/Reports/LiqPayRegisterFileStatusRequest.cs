namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The state of a register file.</summary>
public class LiqPayRegisterFileStatusRequest : LiqPayRequest
{
	/// <summary>The token <see cref="LiqPayRegisterFile.RegisterToken"/> of the request for the file.</summary>
	public string RegisterToken { get; set; } = null!;
}
