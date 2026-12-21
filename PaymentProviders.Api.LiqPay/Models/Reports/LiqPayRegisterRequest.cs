namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The transactions of a day with their compensation amounts.</summary>
public class LiqPayRegisterRequest : LiqPayRequest
{
	/// <summary>The day, such as <c>2021-11-23</c>.</summary>
	public string Date { get; set; } = null!;

	/// <summary>See <see cref="LiqPayFormats"/>. The client reads JSON.</summary>
	public string Format { get; set; } = LiqPayFormats.Json;
}
