using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Parameters every request accepts.</summary>
public abstract class LiqPayRequest
{
	/// <summary>Language of the customer: <c>uk</c> or <c>en</c>.</summary>
	public string? Language { get; set; }

	/// <summary>The operation of the API; the client sets it.</summary>
	[JsonProperty("action")]
	internal string? Operation { get; set; }
}
