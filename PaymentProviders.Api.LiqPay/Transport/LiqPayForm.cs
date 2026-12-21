using Newtonsoft.Json;
using Refit;

namespace PaymentProviders.Api.LiqPay.Transport;

/// <summary>The body of every request: the signed operation.</summary>
internal sealed class LiqPayForm
{
	public LiqPayForm(string data, string signature)
	{
		Data = data;
		Signature = signature;
	}

	[AliasAs("data")]
	[JsonProperty("data")]
	public string Data { get; }

	[AliasAs("signature")]
	[JsonProperty("signature")]
	public string Signature { get; }
}
