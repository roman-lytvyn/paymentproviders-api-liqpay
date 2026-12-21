using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Browser data of 3-D Secure 2.0.</summary>
public class LiqPayThreeDsInfo
{
	/// <summary>Address that receives the <c>cres</c> of the issuer.</summary>
	[JsonProperty("notificationURL")]
	public string NotificationUrl { get; set; } = null!;
	[JsonProperty("threeDSRequestorURL")]
	public string RequestorUrl { get; set; } = null!;
	[JsonProperty("browserAcceptHeader")]
	public string BrowserAcceptHeader { get; set; } = null!;
	[JsonProperty("browserUserAgent")]
	public string BrowserUserAgent { get; set; } = null!;
	[JsonProperty("browserLanguage")]
	public string BrowserLanguage { get; set; } = null!;
	[JsonProperty("browserColorDepth")]
	public string BrowserColorDepth { get; set; } = null!;
	[JsonProperty("browserScreenHeight")]
	public string BrowserScreenHeight { get; set; } = null!;
	[JsonProperty("browserScreenWidth")]
	public string BrowserScreenWidth { get; set; } = null!;
	[JsonProperty("browserTZ")]
	public string BrowserTimeZone { get; set; } = null!;
	[JsonProperty("browserJavaEnabled")]
	public bool? BrowserJavaEnabled { get; set; }
	[JsonProperty("browserJavascriptEnabled")]
	public bool? BrowserJavascriptEnabled { get; set; }
}
