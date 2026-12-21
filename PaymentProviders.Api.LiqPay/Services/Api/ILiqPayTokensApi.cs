using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayTokensApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> Create([Body] LiqPayTokenCreateRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> CreateUnique([Body] LiqPayTokenCreateRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> Update([Body] LiqPayTokenUpdateRequest request, CancellationToken cancellationToken);
}
