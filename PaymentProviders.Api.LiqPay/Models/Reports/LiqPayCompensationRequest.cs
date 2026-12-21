namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The compensations of a day, or the transactions of one compensation. Give <see cref="Date"/> or <see cref="CompensationId"/>.</summary>
public class LiqPayCompensationRequest : LiqPayRequest
{
	/// <summary>The day, such as <c>2021-11-23</c>.</summary>
	public string? Date { get; set; }

	public long? CompensationId { get; set; }

	/// <summary>See <see cref="LiqPayFormats"/>. The client reads JSON.</summary>
	public string RespFormat { get; set; } = LiqPayFormats.Json;
}
