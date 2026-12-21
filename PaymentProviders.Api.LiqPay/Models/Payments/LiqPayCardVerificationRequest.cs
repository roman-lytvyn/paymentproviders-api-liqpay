using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Checks a card without a payment.</summary>
public class LiqPayCardVerificationRequest : LiqPayOrderRequest
{
	public string Description { get; set; } = null!;
	public string Card { get; set; } = null!;
	public string CardExpMonth { get; set; } = null!;
	public string CardExpYear { get; set; } = null!;
	public string CardCvv { get; set; } = null!;
	public string Ip { get; set; } = null!;
	[JsonProperty("verifycode")]
	public string? VerifyCode { get; set; }
}
