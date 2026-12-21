using Newtonsoft.Json;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The payments of a period.</summary>
public class LiqPayArchiveRequest : LiqPayRequest
{
	[JsonConverter(typeof(UnixTimeConverter), true)]
	public DateTimeOffset DateFrom { get; set; }

	[JsonConverter(typeof(UnixTimeConverter), true)]
	public DateTimeOffset DateTo { get; set; }

	/// <summary>See <see cref="LiqPayFormats"/>. The client reads JSON.</summary>
	public string RespFormat { get; set; } = LiqPayFormats.Json;
}
