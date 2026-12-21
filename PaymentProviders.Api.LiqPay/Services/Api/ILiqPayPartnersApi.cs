using PaymentProviders.Api.LiqPay.Models;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayPartnersApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayMerchant>> GetStore([Body] LiqPayStoreRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMerchant>> FindStoreByPhone([Body] LiqPayStoreByPhoneRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayShopKeys>> CreateStore([Body] LiqPayShopRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayShopKeys>> UpdateStore([Body] LiqPayShopRequest request, CancellationToken cancellationToken);

	[Post("/api/registration/request")]
	Task<ApiResponse<LiqPayShopKeys>> RegisterStore([Body] LiqPayShopRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMccCodes>> ListMccCodes([Body] LiqPayMccCodesRequest request, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMccDocuments>> ListMccDocuments([Body] LiqPayMccDocumentsRequest request, CancellationToken cancellationToken);
}
