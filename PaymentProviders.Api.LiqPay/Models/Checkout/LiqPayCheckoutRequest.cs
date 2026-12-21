using Newtonsoft.Json;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A payment on LiqPay's page.</summary>
public class LiqPayCheckoutRequest : LiqPayChargeRequest
{
	/// <summary>See <see cref="LiqPayActions"/>.</summary>
	[JsonIgnore]
	public string Action
	{
		get => Operation!;
		set => Operation = value;
	}

	/// <summary>Creates a payment with the <see cref="LiqPayActions.Pay"/> action.</summary>
	public LiqPayCheckoutRequest() => Operation = LiqPayActions.Pay;

	/// <summary>Address the customer returns to, up to 510 characters.</summary>
	public string? ResultUrl { get; set; }

	/// <summary>Until when the customer can pay.</summary>
	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }

	/// <summary>Ways to pay shown on the page, comma separated, see <see cref="LiqPayPayTypes"/>.</summary>
	public string? Paytypes { get; set; }

	/// <summary><c>Y</c> asks for a verification code in the callback.</summary>
	[JsonProperty("verifycode")]
	public string? VerifyCode { get; set; }

	/// <summary><c>1</c> makes a regular payment.</summary>
	public string? Subscribe { get; set; }

	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? SubscribeDateStart { get; set; }

	/// <summary>See <see cref="LiqPayPeriodicities"/>.</summary>
	public string? SubscribePeriodicity { get; set; }

	/// <summary><c>1</c> asks for a card token in the callback.</summary>
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }

	/// <summary>Id of the customer for one click payment with Masterpass.</summary>
	public string? CustomerUserId { get; set; }
}
