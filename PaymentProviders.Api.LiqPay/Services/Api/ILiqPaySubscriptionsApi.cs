using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPaySubscriptionsApi
{
	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayActions.Subscribe)]
	Task<ApiResponse<LiqPayPayment>> Create([Body] LiqPaySubscriptionRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.SubscribeUpdate)]
	Task<ApiResponse<LiqPayPayment>> Update([Body] LiqPaySubscriptionUpdateRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Unsubscribe)]
	Task<ApiResponse<LiqPayPayment>> Cancel([Body] LiqPayOrderRequest request, CancellationToken cancellationToken);
}
