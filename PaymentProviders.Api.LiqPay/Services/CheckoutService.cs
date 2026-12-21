using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>
/// LiqPay's hosted payment page. The customer pays on LiqPay's site, so there is no call to the API here: the service
/// encodes and signs the payment and returns a <see cref="LiqPayCheckoutForm"/> that the customer's browser posts to
/// LiqPay. The result of the payment arrives in a callback, see <see cref="Webhooks.LiqPayCallbacks"/>.
/// </summary>
public class CheckoutService
{
	private readonly LiqPaySigner _signer;

	internal CheckoutService(LiqPaySigner signer) => _signer = signer;

	/// <summary>Builds the signed form that opens the payment page. Nothing is sent from your server.</summary>
	public LiqPayCheckoutForm BuildForm(LiqPayCheckoutRequest request)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var parameters = LiqPaySigner.Parameters(request);
		parameters["action"] = request.Action;
		var form = _signer.Sign(parameters);
		return new LiqPayCheckoutForm(LiqPayTransport.CheckoutUrl, form["data"], form["signature"]);
	}
}
