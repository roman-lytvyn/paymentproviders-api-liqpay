using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Lists the units of measure of invoice lines.</summary>
public class LiqPayUnitsRequest : LiqPayRequest
{
	/// <summary>With a <see cref="LiqPayRequest.Language"/>, leaves the language out of the field names.</summary>
	[JsonProperty("hide_name_lang")]
	public bool? HideLanguageInNames { get; set; }
}
