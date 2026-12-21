using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayTokensApi
{
	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.TokenCreate)]
	Task<ApiResponse<LiqPayCardToken>> Create([Body] LiqPayTokenCreateRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.TokenCreateUnique)]
	Task<ApiResponse<LiqPayCardToken>> CreateUnique([Body] LiqPayTokenCreateRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.TokenUpdate)]
	Task<ApiResponse<LiqPayCardToken>> Update([Body] LiqPayTokenUpdateRequest request, CancellationToken cancellationToken);
}
