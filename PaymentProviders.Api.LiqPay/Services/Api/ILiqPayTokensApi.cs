using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayTokensApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> Create([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> CreateUnique([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayCardToken>> Update([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);
}
