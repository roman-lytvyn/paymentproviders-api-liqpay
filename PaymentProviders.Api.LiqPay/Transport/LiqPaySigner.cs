using PaymentProviders.Api.LiqPay.Models;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.LiqPay.Transport;

/// <summary>Turns the parameters of an operation into the <c>data</c> and <c>signature</c> LiqPay expects.</summary>
internal sealed class LiqPaySigner
{
	public const int ApiVersion = 7;

	private readonly LiqPayApiSettings _settings;

	public LiqPaySigner(LiqPayApiSettings settings) => _settings = settings;

	/// <summary>Signs a request model that already names its operation.</summary>
	public Dictionary<string, string> Sign(LiqPayRequest request) => Sign(Parameters(request));

	/// <param name="parameters">Parameters of the operation as JSON, including its <c>action</c>.</param>
	public Dictionary<string, string> Sign(JObject parameters)
	{
		if (string.IsNullOrWhiteSpace((string?)parameters["action"]))
			throw new ArgumentException("An action is required.", nameof(parameters));

		parameters["version"] = ApiVersion;
		parameters["public_key"] = _settings.PublicKey;

		var data = Convert.ToBase64String(Encoding.UTF8.GetBytes(parameters.ToString(Formatting.None)));
		return new Dictionary<string, string> { ["data"] = data, ["signature"] = LiqPaySignature.Sign(_settings.PrivateKey, data) };
	}

	/// <summary>The fields of a request model, as JSON.</summary>
	private static JObject Parameters(object request) => JObject.FromObject(request, LiqPayJson.Serializer);
}
