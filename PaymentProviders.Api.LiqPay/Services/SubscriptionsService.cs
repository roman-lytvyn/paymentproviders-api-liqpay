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
		_transport.SendAsync(_transport.SubscriptionsApi.Create(_transport.Pack(LiqPayActions.Subscribe, request), cancellationToken));

	/// <summary>Changes the amount, currency or description (<c>subscribe_update</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> UpdateAsync(LiqPaySubscriptionUpdateRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.SubscriptionsApi.Update(_transport.Pack(LiqPayOperations.SubscribeUpdate, request), cancellationToken));

	/// <summary>Stops a regular payment (<c>unsubscribe</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> CancelAsync(LiqPayOrderRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.SubscriptionsApi.Cancel(_transport.Pack(LiqPayOperations.Unsubscribe, request), cancellationToken));
}
