using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Services.Api;
using Refit;

namespace PaymentProviders.Api.LiqPay.Transport;

internal sealed class LiqPayTransport
{
	public const int ApiVersion = 7;
	public const string BaseUrl = "https://www.liqpay.ua";
	public const string CheckoutUrl = "https://www.liqpay.ua/api/3/checkout";

	private readonly LiqPayApiSettings _settings;

	public LiqPayTransport(LiqPayApiSettings settings, HttpClient client)
	{
		_settings = settings;

		var refit = new RefitSettings { ContentSerializer = new NewtonsoftJsonContentSerializer(LiqPayJson.Settings) };
		PaymentsApi = RestService.For<ILiqPayPaymentsApi>(client, refit);
		SubscriptionsApi = RestService.For<ILiqPaySubscriptionsApi>(client, refit);
		InvoicesApi = RestService.For<ILiqPayInvoicesApi>(client, refit);
		TokensApi = RestService.For<ILiqPayTokensApi>(client, refit);
		TransfersApi = RestService.For<ILiqPayTransfersApi>(client, refit);
		ReportsApi = RestService.For<ILiqPayReportsApi>(client, refit);
		PartnersApi = RestService.For<ILiqPayPartnersApi>(client, refit);
	}

	public ILiqPayPaymentsApi PaymentsApi { get; }

	public ILiqPaySubscriptionsApi SubscriptionsApi { get; }

	public ILiqPayInvoicesApi InvoicesApi { get; }

	public ILiqPayTokensApi TokensApi { get; }

	public ILiqPayTransfersApi TransfersApi { get; }

	public ILiqPayReportsApi ReportsApi { get; }

	public ILiqPayPartnersApi PartnersApi { get; }

	/// <summary>The form fields of a request: the <c>data</c> and its <c>signature</c>.</summary>
	/// <param name="action">Operation of the API.</param>
	/// <param name="request">Parameters of the operation.</param>
	public Dictionary<string, string> Pack(string action, LiqPayRequest request)
	{
		if (string.IsNullOrWhiteSpace(action))
			throw new ArgumentException("An action is required.", nameof(action));

		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var body = JObject.FromObject(request, LiqPayJson.Serializer);
		body["version"] = ApiVersion;
		body["public_key"] = _settings.PublicKey;
		body["action"] = action;

		var data = Convert.ToBase64String(Encoding.UTF8.GetBytes(body.ToString(Formatting.None)));
		return new Dictionary<string, string> { ["data"] = data, ["signature"] = LiqPaySignature.Sign(_settings.PrivateKey, data) };
	}

	/// <summary>Reads an answer. It is refused when it reports an error or a failed payment.</summary>
	public Task<LiqPayResponse<T>> SendAsync<T>(Task<ApiResponse<T>> call) where T : LiqPayResult =>
		SendAsync(call, IsRefused);

	/// <summary>Reads an answer; <paramref name="refused"/> tells whether the operation was not done.</summary>
	public async Task<LiqPayResponse<T>> SendAsync<T>(Task<ApiResponse<T>> call, Func<T, bool> refused) where T : LiqPayResult
	{
		using var response = await call.ConfigureAwait(false);

		var result = new LiqPayResponse<T> { StatusCode = response.StatusCode };
		if (!response.IsSuccessStatusCode)
			result.Error = ReadError(response.Error?.Content, response.StatusCode);
		else if (response.Error != null)
			result.Error = new LiqPayError { Message = response.Error.InnerException?.Message ?? response.Error.Message };
		else if (response.Content == null)
			result.Error = new LiqPayError { Message = response.StatusCode.ToString() };
		else
		{
			result.Value = response.Content;
			if (refused(response.Content))
				result.Error = new LiqPayError
				{
					Code = response.Content.ErrCode,
					Message = response.Content.ErrDescription ?? response.Content.Status ?? response.StatusCode.ToString()
				};
		}

		return result;
	}

	/// <summary>The operation was not done: the request is wrong or the payment failed.</summary>
	public static bool IsRefused(LiqPayResult answer) =>
		answer.Result == "error" || answer.Status is "error" or "failure";

	private static LiqPayError ReadError(string? body, HttpStatusCode status)
	{
		var answer = LiqPayJson.ReadObject(body);
		if (answer == null)
			return new LiqPayError { Message = string.IsNullOrWhiteSpace(body) ? status.ToString() : body };

		return new LiqPayError
		{
			Code = Text(answer, "err_code") ?? Text(answer, "code"),
			Message = Text(answer, "err_description") ?? Text(answer, "status") ?? status.ToString()
		};
	}

	private static string? Text(JObject answer, string name) =>
		answer[name] is JValue { Value: not null } token ? Convert.ToString(token.Value, System.Globalization.CultureInfo.InvariantCulture) : null;
}
