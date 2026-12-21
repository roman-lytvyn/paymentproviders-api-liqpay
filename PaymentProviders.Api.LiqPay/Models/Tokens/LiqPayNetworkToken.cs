using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A token of a payment system.</summary>
public class LiqPayNetworkToken
{
	[JsonProperty("tokenRef")]
	public string? TokenRef { get; set; }
	[JsonProperty("tokenSuffix")]
	public string? TokenSuffix { get; set; }
	[JsonProperty("tokenExpDate")]
	public string? TokenExpDate { get; set; }
	/// <summary><c>INACTIVE</c>, <c>ACTIVE</c>, <c>SUSPENDED</c> or <c>DELETED</c>.</summary>
	public string? Status { get; set; }
}
