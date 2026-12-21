using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayPaymentsApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Pay([Body] LiqPayCardPaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Hold([Body] LiqPayCardPaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> CompleteHold([Body] LiqPayHoldCompletionRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayByToken([Body] LiqPayTokenPaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayCash([Body] LiqPayCodePaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayByQr([Body] LiqPayCodePaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayQrCode>> CreateStaticQr([Body] LiqPayStaticQrRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPreparedPayment>> Prepare([Body] LiqPayPrepareRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMpiResult>> CheckThreeDs([Body] LiqPayMpiRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> VerifyCard([Body] LiqPayCardVerificationRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Confirm([Body] LiqPayConfirmRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> GetStatus([Body] LiqPayOrderRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayRefund>> Refund([Body] LiqPayRefundRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> AddInfo([Body] LiqPayPaymentInfoRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayResult>> SendReceipt([Body] LiqPayReceiptRequest request, CancellationToken cancellationToken);
}
