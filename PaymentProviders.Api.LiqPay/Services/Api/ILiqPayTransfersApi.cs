using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayTransfersApi
{
	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.PayOut)]
	Task<ApiResponse<LiqPayPayment>> PayOut([Body] LiqPayPayoutRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.DebitCard)]
	Task<ApiResponse<LiqPayPayment>> DebitCard([Body] LiqPayCardDebitRequest request, CancellationToken cancellationToken);
}
