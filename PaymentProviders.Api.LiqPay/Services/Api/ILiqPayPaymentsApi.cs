using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayPaymentsApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Pay([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Hold([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> CompleteHold([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayByToken([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayCash([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayByQr([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayQrCode>> CreateStaticQr([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPreparedPayment>> Prepare([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMpiResult>> CheckThreeDs([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> VerifyCard([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Confirm([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayRefund>> Refund([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> AddInfo([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayResult>> SendReceipt([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> GetStatus([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);
}
