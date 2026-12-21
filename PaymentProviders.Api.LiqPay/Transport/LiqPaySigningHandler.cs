using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.LiqPay.Transport;

/// <summary>
/// Signs every request: the JSON body becomes the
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

		var body = await request.Content.ReadAsStringAsync().ConfigureAwait(false);
		request.Content.Dispose();
		if (JToken.Parse(body) is not JObject parameters)
			throw new ArgumentNullException("request", "A request is required.");
		request.Content = new FormUrlEncodedContent(_signer.Sign(parameters));

		return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
	}
}
