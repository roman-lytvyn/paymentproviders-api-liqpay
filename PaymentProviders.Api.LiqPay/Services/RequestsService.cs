using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Calls an action of the API with parameters of your own.</summary>
public class RequestsService
{
	private readonly LiqPayTransport _transport;

	internal RequestsService(LiqPayTransport transport) => _transport = transport;

	/// <summary>Signs and sends an action. The version and public key are added to the parameters.</summary>
	/// <param name="action">The <c>action</c> parameter.</param>
	/// <param name="parameters">The request fields, sent as given.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<Dictionary<string, dynamic>>> SendAsync(string action, Dictionary<string, dynamic>? parameters = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<Dictionary<string, dynamic>>(action, parameters, cancellationToken);
}
