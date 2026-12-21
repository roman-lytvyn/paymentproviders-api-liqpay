using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayPartnersApi
{
	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.AgentInfoMerchant)]
	Task<ApiResponse<LiqPayMerchant>> GetStore([Body] LiqPayStoreRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.AgentInfoUser)]
	Task<ApiResponse<LiqPayMerchant>> FindStoreByPhone([Body] LiqPayStoreByPhoneRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.AgentShopCreate)]
	Task<ApiResponse<LiqPayShopKeys>> CreateStore([Body] LiqPayShopRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.AgentShopEdit)]
	Task<ApiResponse<LiqPayShopKeys>> UpdateStore([Body] LiqPayShopRequest request, CancellationToken cancellationToken);

	[Post("/api/registration/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.AgentShopRegister)]
	Task<ApiResponse<LiqPayShopKeys>> RegisterStore([Body] LiqPayShopRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.AgentInfoMccCodes)]
	Task<ApiResponse<LiqPayMccCodes>> ListMccCodes([Body] LiqPayMccCodesRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	[Headers(LiqPayHeaders.Action + ": " + LiqPayOperations.AgentInfoMccDocs)]
	Task<ApiResponse<LiqPayMccDocuments>> ListMccDocuments([Body] LiqPayMccDocumentsRequest request, CancellationToken cancellationToken);
}
