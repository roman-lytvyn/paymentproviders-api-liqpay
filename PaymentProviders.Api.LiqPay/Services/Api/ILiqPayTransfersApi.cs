using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayTransfersApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayOut([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> DebitCard([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);
}
