using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayInvoicesApi
{
	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.InvoiceSend)]
	Task<ApiResponse<LiqPayInvoice>> Send([Body] LiqPayInvoiceRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.InvoiceCancel)]
	Task<ApiResponse<LiqPayInvoice>> Cancel([Body] LiqPayOrderRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.InvoiceUnits)]
	Task<ApiResponse<LiqPayUnitList>> ListUnits([Body] LiqPayUnitsRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.InvoiceUnitsByLanguage)]
	Task<ApiResponse<LiqPayUnitList>> ListUnitsByLanguage([Body] LiqPayUnitsRequest request, CancellationToken cancellationToken);
}
