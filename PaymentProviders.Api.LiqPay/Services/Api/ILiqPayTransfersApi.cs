using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayTransfersApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayOut([Body] LiqPayPayoutRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> DebitCard([Body] LiqPayCardDebitRequest request, CancellationToken cancellationToken);
}
