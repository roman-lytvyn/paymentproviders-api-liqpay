using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;

namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>
/// Remembers every operation the tests send and how LiqPay answered. Every operation is posted to the same address, so
/// the operation is the <c>action</c> inside the <c>data</c> field. LiqPay answers 200 whatever the outcome, so an answer
/// that reports an error or a failed payment is recorded as 422.
/// </summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Action, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var action = request.Content == null ? null : ActionOf(await request.Content.ReadAsStringAsync());
		var response = await base.SendAsync(request, cancellationToken);
		if (action != null)
		{
			var status = (int)response.StatusCode;
			if (response.IsSuccessStatusCode)
			{
				await response.Content.LoadIntoBufferAsync();
				if (IsRefused(await response.Content.ReadAsStringAsync()))
					status = 422;
			}
			Calls.Enqueue((action, status));
		}
		return response;
	}

	private static string? ActionOf(string form)
	{
		var data = form.Split('&')
			.Select(pair => pair.Split('=', 2))
			.Where(pair => pair.Length == 2 && pair[0] == "data")
			.Select(pair => Uri.UnescapeDataString(pair[1].Replace('+', ' ')))
			.FirstOrDefault();
		if (data == null)
			return null;

		try
		{
			using var document = JsonDocument.Parse(Convert.FromBase64String(data));
			return document.RootElement.TryGetProperty("action", out var action) ? action.GetString() : null;
		}
		catch (Exception ex) when (ex is FormatException or JsonException)
		{
			return null;
		}
	}

	private static bool IsRefused(string body)
	{
		try
		{
			using var document = JsonDocument.Parse(body);
			var root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
				return false;
			return root.TryGetProperty("result", out var result) && result.ValueKind == JsonValueKind.String && result.GetString() == "error"
				|| root.TryGetProperty("status", out var status) && status.ValueKind == JsonValueKind.String && status.GetString() is "error" or "failure";
		}
		catch (JsonException)
		{
			return true;
		}
	}
}
