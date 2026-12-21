using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayReportsApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayTransactionList>> GetPayments([Body] LiqPayArchiveRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayTransactionList>> GetCompensations([Body] LiqPayCompensationRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayTransactionList>> GetRegister([Body] LiqPayRegisterRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayRegisterFile>> RequestRegisterFile([Body] LiqPayRegisterFileRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayRegisterFile>> GetRegisterFileStatus([Body] LiqPayRegisterFileStatusRequest request, CancellationToken cancellationToken);
}
