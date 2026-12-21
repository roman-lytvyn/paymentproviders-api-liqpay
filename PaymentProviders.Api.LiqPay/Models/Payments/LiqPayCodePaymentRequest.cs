using Newtonsoft.Json;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A cash payment at a terminal, or a payment by QR code.</summary>
public class LiqPayCodePaymentRequest : LiqPayChargeRequest
{
	public string? Ip { get; set; }
	public string? Phone { get; set; }
	public string? Prepare { get; set; }

	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }

	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }
}
