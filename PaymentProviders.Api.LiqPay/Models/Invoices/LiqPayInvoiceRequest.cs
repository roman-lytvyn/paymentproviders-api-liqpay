using Newtonsoft.Json;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>An invoice sent by e-mail or to the Privat24 app. Either <see cref="Email"/> or <see cref="Phone"/> is needed.</summary>
public class LiqPayInvoiceRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string? Email { get; set; }
	public string? Phone { get; set; }
	/// <summary>See <see cref="LiqPayActions"/>.</summary>
	public string? ActionPayment { get; set; }

	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }

	public List<LiqPayInvoiceGood>? Goods { get; set; }
	public string? ResultUrl { get; set; }
	public string? ServerUrl { get; set; }
	public LiqPayReceiptData? RroInfo { get; set; }
}
