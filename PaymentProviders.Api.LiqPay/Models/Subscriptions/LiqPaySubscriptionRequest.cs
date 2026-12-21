using Newtonsoft.Json;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A regular payment started from your server.</summary>
public class LiqPaySubscriptionRequest : LiqPayCardDataRequest
{
	public string? Ip { get; set; }
	public string? Phone { get; set; }
	public string? Prepare { get; set; }
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }
	public bool? IsRecurring { get; set; }

	/// <summary><c>1</c> makes a regular payment.</summary>
	public string Subscribe { get; set; } = "1";

	/// <summary>The first payment; a date in the past starts the subscription at once.</summary>
	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? SubscribeDateStart { get; set; }

	/// <summary>See <see cref="LiqPayPeriodicities"/>.</summary>
	public string SubscribePeriodicity { get; set; } = null!;
}
