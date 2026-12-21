using Newtonsoft.Json;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A QR code that can be printed and paid.</summary>
public class LiqPayStaticQrRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string? ServerUrl { get; set; }

	/// <summary>Until when the code can be paid.</summary>
	[JsonConverter(typeof(UnixTimeConverter))]
	public DateTimeOffset? FinalDate { get; set; }
}
