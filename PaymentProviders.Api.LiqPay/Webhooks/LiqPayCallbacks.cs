using System.Text;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Webhooks;

/// <summary>
/// Checks and reads the callbacks LiqPay posts to <c>server_url</c>: a form with the fields <c>data</c> and
/// <c>signature</c>.
/// </summary>
public class LiqPayCallbacks
{
	private readonly string _publicKey;
	private readonly string _privateKey;

	public LiqPayCallbacks(string publicKey, string privateKey)
	{
		if (string.IsNullOrWhiteSpace(publicKey))
			throw new ArgumentException("A public key is required.", nameof(publicKey));
		if (string.IsNullOrWhiteSpace(privateKey))
			throw new ArgumentException("A private key is required.", nameof(privateKey));

		_publicKey = publicKey;
		_privateKey = privateKey;
	}

	/// <summary>Checks the signature and that the callback is for this store.</summary>
	/// <param name="data">The <c>data</c> field as received.</param>
	/// <param name="signature">The <c>signature</c> field as received.</param>
	public bool Verify(string? data, string? signature) =>
		!string.IsNullOrEmpty(data)
		&& LiqPaySignature.Matches(signature, LiqPaySignature.Sign(_privateKey, data!))
		&& Decode(data!) is { } answer
		&& (string?)answer["public_key"] == _publicKey;

	/// <summary>Reads the payment of a callback. Verify it first.</summary>
	/// <param name="data">The <c>data</c> field as received.</param>
	/// <exception cref="ArgumentException">The value is not base64 of a JSON object.</exception>
	public static LiqPayPayment Parse(string data) =>
		Decode(data)?.ToObject<LiqPayPayment>(LiqPayJson.Serializer)
		?? throw new ArgumentException("The value holds no callback data.", nameof(data));

	private static JObject? Decode(string data)
	{
		try
		{
			return LiqPayJson.ReadObject(Encoding.UTF8.GetString(Convert.FromBase64String(data ?? "")));
		}
		catch (FormatException)
		{
			return null;
		}
	}
}
