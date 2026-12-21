using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPaySubscriptionsApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Create([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Update([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Cancel([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);
}
