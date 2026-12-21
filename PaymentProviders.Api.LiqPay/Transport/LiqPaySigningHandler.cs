using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.LiqPay.Transport;

/// <summary>
/// Signs every request: the JSON body and the operation named by the <see cref="LiqPayHeaders.Action"/> header become the
/// <c>data</c> and <c>signature</c> form fields LiqPay expects.
/// </summary>
internal sealed class LiqPaySigningHandler : DelegatingHandler
{
	private readonly LiqPaySigner _signer;

	public LiqPaySigningHandler(LiqPaySigner signer, HttpMessageHandler innerHandler) : base(innerHandler) => _signer = signer;

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request.Content == null)
			throw new ArgumentNullException("request", "A request is required.");

		var action = request.Headers.TryGetValues(LiqPayHeaders.Action, out var values) ? values.Single() : throw new InvalidOperationException("The operation is not named.");
		request.Headers.Remove(LiqPayHeaders.Action);

		var body = await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
		request.Content.Dispose();
		if (JToken.Parse(body) is not JObject parameters)
			throw new ArgumentNullException("request", "A request is required.");
		request.Content = new FormUrlEncodedContent(_signer.Sign(action, parameters));

		return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
	}
}
