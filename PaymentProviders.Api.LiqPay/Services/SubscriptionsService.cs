using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Regular payments.</summary>
public class SubscriptionsService
{
	private readonly LiqPayTransport _transport;

	internal SubscriptionsService(LiqPayTransport transport) => _transport = transport;

	/// <summary>Starts a regular payment with card data (<c>subscribe</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> CreateAsync(LiqPaySubscriptionRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>(LiqPayActions.Subscribe, request, cancellationToken);

	/// <summary>Changes the amount, currency or description (<c>subscribe_update</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> UpdateAsync(LiqPaySubscriptionUpdateRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("subscribe_update", request, cancellationToken);

	/// <summary>Stops a regular payment (<c>unsubscribe</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> CancelAsync(string orderId, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("unsubscribe", PaymentsService.Order(orderId), cancellationToken);
}
