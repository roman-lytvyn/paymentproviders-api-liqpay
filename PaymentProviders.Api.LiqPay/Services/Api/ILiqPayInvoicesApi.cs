using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayInvoicesApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayInvoice>> Send([Body] LiqPayInvoiceRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayInvoice>> Cancel([Body] LiqPayOrderRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayUnitList>> ListUnits([Body] LiqPayUnitsRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayUnitList>> ListUnitsByLanguage([Body] LiqPayUnitsRequest request, CancellationToken cancellationToken);
}
