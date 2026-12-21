using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The card check that runs before a payment with 3-D Secure.</summary>
public class LiqPayMpiRequest : LiqPayOrderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string Card { get; set; } = null!;
	public string CardExpMonth { get; set; } = null!;
	public string CardExpYear { get; set; } = null!;
	public string CardCvv { get; set; } = null!;
	public string Ip { get; set; } = null!;
	public string Email { get; set; } = null!;
	public string? ActionPayment { get; set; }

	/// <summary>Browser data of 3-D Secure 2.0.</summary>
	[JsonProperty("threeDSInfo")]
	public LiqPayThreeDsInfo? ThreeDsInfo { get; set; }
}
