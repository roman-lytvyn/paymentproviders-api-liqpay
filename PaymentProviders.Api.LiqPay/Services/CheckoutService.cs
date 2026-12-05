using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>LiqPay's own payment page.</summary>
public class CheckoutService
{
	private readonly LiqPayTransport _transport;

	internal CheckoutService(LiqPayTransport transport) => _transport = transport;

	/// <summary>The signed form that opens the payment page. Nothing is sent from your server.</summary>
	public LiqPayCheckoutForm CreateForm(LiqPayCheckoutRequest request)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		var (data, signature) = _transport.Pack(request.Action, request);
		return new LiqPayCheckoutForm(LiqPayTransport.CheckoutUrl, data, signature);
	}
}
