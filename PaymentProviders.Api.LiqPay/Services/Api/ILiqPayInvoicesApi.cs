using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayInvoicesApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayInvoice>> Send([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayInvoice>> Cancel([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayUnitList>> ListUnits([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);
}
