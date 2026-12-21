using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using Refit;

namespace PaymentProviders.Api.LiqPay.Services.Api;

internal interface ILiqPayPartnersApi
{
	[Post("/api/request")]
	Task<ApiResponse<LiqPayMerchant>> GetStore([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMerchant>> FindStoreByPhone([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayShopKeys>> CreateStore([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayShopKeys>> UpdateStore([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/registration/request")]
	Task<ApiResponse<LiqPayShopKeys>> RegisterStore([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMccCodes>> ListMccCodes([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);

	[Post("/api/request")]
	Task<ApiResponse<LiqPayMccDocuments>> ListMccDocuments([Body(BodySerializationMethod.UrlEncoded)] LiqPayForm form, CancellationToken cancellationToken);
}
