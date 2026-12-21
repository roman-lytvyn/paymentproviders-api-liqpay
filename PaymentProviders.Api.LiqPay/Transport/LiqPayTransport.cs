using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Models;

namespace PaymentProviders.Api.LiqPay.Transport;

internal sealed class LiqPayTransport
{
	public const int ApiVersion = 7;
	public const string RequestUrl = "https://www.liqpay.ua/api/request";
	public const string RegistrationUrl = "https://www.liqpay.ua/api/registration/request";
	public const string CheckoutUrl = "https://www.liqpay.ua/api/3/checkout";

	private readonly HttpClient _client;

	public LiqPayTransport(LiqPayApiSettings settings, HttpClient client)
	{
		Settings = settings;
		_client = client;
	}

	public LiqPayApiSettings Settings { get; }

	/// <summary>The <c>data</c> and <c>signature</c> of a request.</summary>
	/// <param name="action">Operation of the API.</param>
	/// <param name="request">Parameters of the operation.</param>
	public (string Data, string Signature) Pack(string action, LiqPayRequest request)
	{
		if (string.IsNullOrWhiteSpace(action))
			throw new ArgumentException("An action is required.", nameof(action));

		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var body = JObject.FromObject(request, LiqPayJson.Serializer);
		body["version"] = ApiVersion;
		body["public_key"] = Settings.PublicKey;
		body["action"] = action;

		var data = Convert.ToBase64String(Encoding.UTF8.GetBytes(body.ToString(Formatting.None)));
		return (data, LiqPaySignature.Sign(Settings.PrivateKey, data));
	}

	/// <summary>Runs an operation. The answer is refused when it reports an error or a failed payment.</summary>
	public Task<LiqPayResponse<T>> SendAsync<T>(string action, LiqPayRequest request, CancellationToken cancellationToken,
		string url = RequestUrl) where T : class =>
		SendAsync<T>(action, request, IsRefused, url, cancellationToken);

	public Task<LiqPayResponse<T>> SendAsync<T>(string action, LiqPayRequest request, Func<JObject, bool> refused, string url,
		CancellationToken cancellationToken) where T : class
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		return SendCoreAsync<T>(action, request, refused, url, cancellationToken);
	}

	private async Task<LiqPayResponse<T>> SendCoreAsync<T>(string action, LiqPayRequest request, Func<JObject, bool> refused, string url,
		CancellationToken cancellationToken) where T : class
	{
		var (data, signature) = Pack(action, request);
		using var content = new FormUrlEncodedContent(new[]
		{
			new KeyValuePair<string, string>("data", data),
			new KeyValuePair<string, string>("signature", signature)
		});
		using var response = await _client.PostAsync(url, content, cancellationToken).ConfigureAwait(false);
		var text = response.Content == null ? "" : await response.Content.ReadAsStringAsync().ConfigureAwait(false);

		var result = new LiqPayResponse<T> { StatusCode = response.StatusCode };
		var answer = LiqPayJson.ReadObject(text);
		if (answer == null)
		{
			result.Error = new LiqPayError { Message = string.IsNullOrWhiteSpace(text) ? response.StatusCode.ToString() : text };
			return result;
		}

		if (!response.IsSuccessStatusCode || refused(answer))
			result.Error = new LiqPayError
			{
				Code = Text(answer, "err_code") ?? Text(answer, "code"),
				Message = Text(answer, "err_description") ?? Text(answer, "status") ?? response.StatusCode.ToString()
			};

		try
		{
			result.Value = answer.ToObject<T>(LiqPayJson.Serializer);
		}
		catch (JsonException ex)
		{
			result.Error ??= new LiqPayError { Message = ex.Message };
		}

		return result;
	}

	/// <summary>The operation was not done: the request is wrong or the payment failed.</summary>
	public static bool IsRefused(JObject answer) =>
		Text(answer, "result") == "error" || Text(answer, "status") is "error" or "failure";

	private static string? Text(JObject answer, string name)
	{
		var value = answer[name] is JValue token ? Convert.ToString(token.Value, CultureInfo.InvariantCulture) : null;
		return string.IsNullOrEmpty(value) ? null : value;
	}
}
