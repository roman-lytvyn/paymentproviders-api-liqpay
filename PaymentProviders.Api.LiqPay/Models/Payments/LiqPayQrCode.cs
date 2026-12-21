using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A static QR code.</summary>
public class LiqPayQrCode : LiqPayResult
{
	public long? Id { get; set; }
	public long? ShopId { get; set; }
	public decimal? Amount { get; set; }
	public string? Currency { get; set; }
	public string? Description { get; set; }
	[JsonProperty("qrdata")]
	public string? QrData { get; set; }
	public string? Url { get; set; }
	public string? CreateDate { get; set; }
	public string? FinalDate { get; set; }
}
