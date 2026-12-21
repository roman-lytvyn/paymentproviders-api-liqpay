using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayPaymentsApi
{
	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayActions.Pay)]
	Task<ApiResponse<LiqPayPayment>> Pay([Body] LiqPayCardPaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayActions.Hold)]
	Task<ApiResponse<LiqPayPayment>> Hold([Body] LiqPayCardPaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.HoldCompletion)]
	Task<ApiResponse<LiqPayPayment>> CompleteHold([Body] LiqPayHoldCompletionRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.PayByToken)]
	Task<ApiResponse<LiqPayPayment>> PayByToken([Body] LiqPayTokenPaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.PayCash)]
	Task<ApiResponse<LiqPayPayment>> PayCash([Body] LiqPayCodePaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.PayByQr)]
	Task<ApiResponse<LiqPayPayment>> PayByQr([Body] LiqPayCodePaymentRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.StaticQrCreate)]
	Task<ApiResponse<LiqPayQrCode>> CreateStaticQr([Body] LiqPayStaticQrRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.PaymentPrepare)]
	Task<ApiResponse<LiqPayPreparedPayment>> Prepare([Body] LiqPayPrepareRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Mpi)]
	Task<ApiResponse<LiqPayMpiResult>> CheckThreeDs([Body] LiqPayMpiRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.CardVerification)]
	Task<ApiResponse<LiqPayPayment>> VerifyCard([Body] LiqPayCardVerificationRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Confirm)]
	Task<ApiResponse<LiqPayPayment>> Confirm([Body] LiqPayConfirmRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Status)]
	Task<ApiResponse<LiqPayPayment>> GetStatus([Body] LiqPayOrderRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Refund)]
	Task<ApiResponse<LiqPayRefund>> Refund([Body] LiqPayRefundRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Data)]
	Task<ApiResponse<LiqPayPayment>> AddInfo([Body] LiqPayPaymentInfoRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Ticket)]
	Task<ApiResponse<LiqPayResult>> SendReceipt([Body] LiqPayReceiptRequest request, CancellationToken cancellationToken);
}
