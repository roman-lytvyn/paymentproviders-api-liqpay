using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayTokensApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> Create([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> CreateUnique([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> Update([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);
}
