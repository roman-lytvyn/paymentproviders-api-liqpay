using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayPaymentsApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Pay([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Hold([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> CompleteHold([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayByToken([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayCash([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> PayByQr([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayQrCode>> CreateStaticQr([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPreparedPayment>> Prepare([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMpiResult>> CheckThreeDs([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> VerifyCard([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> Confirm([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayRefund>> Refund([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> AddInfo([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayResult>> SendReceipt([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayPayment>> GetStatus([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken);
}
