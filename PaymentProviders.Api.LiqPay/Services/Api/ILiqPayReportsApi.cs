using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayReportsApi
{
	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Reports)]
	Task<ApiResponse<LiqPayTransactionList>> GetPayments([Body] LiqPayArchiveRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.ReportsCompensation)]
	Task<ApiResponse<LiqPayTransactionList>> GetCompensations([Body] LiqPayCompensationRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.Register)]
	Task<ApiResponse<LiqPayTransactionList>> GetRegister([Body] LiqPayRegisterRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.RegisterFile)]
	Task<ApiResponse<LiqPayRegisterFile>> RequestRegisterFile([Body] LiqPayRegisterFileRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.RegisterFileStatus)]
	Task<ApiResponse<LiqPayRegisterFile>> GetRegisterFileStatus([Body] LiqPayRegisterFileStatusRequest request, CancellationToken cancellationToken);
}
