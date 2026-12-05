using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Stores an agent creates and manages. The keys of the client are the agent's keys.</summary>
public class PartnersService
{
	private readonly LiqPayTransport _transport;

	internal PartnersService(LiqPayTransport transport) => _transport = transport;

	/// <summary>The store with the public key (<c>agent_info_merchant</c>).</summary>
	public Task<LiqPayResponse<LiqPayMerchant>> GetStoreAsync(string merchantPublicKey, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayMerchant>("agent_info_merchant",
			new JObject { ["merchant_public_key"] = PaymentsService.Required(merchantPublicKey, nameof(merchantPublicKey)) }, cancellationToken);

	/// <summary>The store of the phone number (<c>agent_info_user</c>).</summary>
	public Task<LiqPayResponse<LiqPayMerchant>> FindStoreByPhoneAsync(string phone, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayMerchant>("agent_info_user",
			new JObject { ["phone"] = PaymentsService.Required(phone, nameof(phone)) }, cancellationToken);

	/// <summary>Creates a store (<c>agent_shop_create</c>).</summary>
	public Task<LiqPayResponse<LiqPayShopKeys>> CreateStoreAsync(LiqPayShopRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayShopKeys>("agent_shop_create", request, cancellationToken);

	/// <summary>Changes a store (<c>agent_shop_edit</c>).</summary>
	public Task<LiqPayResponse<LiqPayShopKeys>> UpdateStoreAsync(LiqPayShopRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayShopKeys>("agent_shop_edit", request, cancellationToken);

	/// <summary>Registers a company with its documents (<c>agent_shop_register</c>).</summary>
	public Task<LiqPayResponse<LiqPayShopKeys>> RegisterStoreAsync(LiqPayShopRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayShopKeys>("agent_shop_register", request, cancellationToken, LiqPayTransport.RegistrationUrl);

	/// <summary>The merchant category codes (<c>agent_info_mcc_codes</c>).</summary>
	/// <param name="language"><c>uk</c> or <c>en</c>.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<LiqPayMccCodes>> ListMccCodesAsync(string? language = null, CancellationToken cancellationToken = default)
	{
		var request = new JObject();
		if (language != null)
			request["language"] = language;
		return _transport.SendAsync<LiqPayMccCodes>("agent_info_mcc_codes", request, cancellationToken);
	}

	/// <summary>The documents a merchant category code requires (<c>agent_info_mcc_docs</c>).</summary>
	/// <param name="mccCode">The code.</param>
	/// <param name="language"><c>uk</c> or <c>en</c>.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<LiqPayMccDocuments>> ListMccDocumentsAsync(string mccCode, string? language = null,
		CancellationToken cancellationToken = default)
	{
		var request = new JObject { ["mcc_code"] = PaymentsService.Required(mccCode, nameof(mccCode)) };
		if (language != null)
			request["language"] = language;
		return _transport.SendAsync<LiqPayMccDocuments>("agent_info_mcc_docs", request, cancellationToken);
	}
}
