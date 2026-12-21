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

	/// <param name="action">Operation of the API.</param>
	/// <param name="parameters">Parameters of the operation, as JSON.</param>
	public Dictionary<string, string> Sign(string action, JObject parameters)
	{
		if (string.IsNullOrWhiteSpace(action))
			throw new ArgumentException("An action is required.", nameof(action));

		parameters["version"] = ApiVersion;
		parameters["public_key"] = _settings.PublicKey;
		parameters["action"] = action;

		var data = Convert.ToBase64String(Encoding.UTF8.GetBytes(parameters.ToString(Formatting.None)));
		return new Dictionary<string, string> { ["data"] = data, ["signature"] = LiqPaySignature.Sign(_settings.PrivateKey, data) };
	}

	/// <summary>The fields of a request model, as JSON.</summary>
	public static JObject Parameters(object request) => JObject.FromObject(request, LiqPayJson.Serializer);
}
