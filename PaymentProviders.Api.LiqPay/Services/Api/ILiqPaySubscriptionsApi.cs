using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPaySubscriptionsApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Create([Body] LiqPaySubscriptionRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Update([Body] LiqPaySubscriptionUpdateRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Cancel([Body] LiqPayOrderRequest request, CancellationToken cancellationToken);
}
