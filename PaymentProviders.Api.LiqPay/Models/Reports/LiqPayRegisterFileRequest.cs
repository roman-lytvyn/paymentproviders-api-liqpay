namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A register file of compensations. Give <see cref="CompensationId"/> or <see cref="Date"/>.</summary>
public class LiqPayRegisterFileRequest : LiqPayRequest
{
	public long? CompensationId { get; set; }
	/// <summary>Day of the payments, such as <c>2021-11-23</c>.</summary>
	public string? Date { get; set; }
	/// <summary>Kind of operations: <c>acquiring</c> (default), <c>p2p</c>, <c>p2pdebit</c> or <c>p2pcredit</c>.</summary>
	public string? Type { get; set; }
	/// <summary>See <see cref="LiqPayFormats"/>.</summary>
	public string? RespFormat { get; set; }
}
