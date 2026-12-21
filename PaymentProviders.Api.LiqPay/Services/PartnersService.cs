using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Stores an agent creates and manages. The keys of the client are the agent's keys.</summary>
public class PartnersService
{
	private readonly LiqPayTransport _transport;

	internal PartnersService(LiqPayTransport transport) => _transport = transport;

	/// <summary>The store with the public key (<c>agent_info_merchant</c>).</summary>
	public Task<LiqPayResponse<LiqPayMerchant>> GetStoreAsync(LiqPayStoreRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PartnersApi.GetStore(_transport.Pack(LiqPayOperations.AgentInfoMerchant, request), cancellationToken));

	/// <summary>The store of the phone number (<c>agent_info_user</c>).</summary>
	public Task<LiqPayResponse<LiqPayMerchant>> FindStoreByPhoneAsync(LiqPayStoreByPhoneRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PartnersApi.FindStoreByPhone(_transport.Pack(LiqPayOperations.AgentInfoUser, request), cancellationToken));

	/// <summary>Creates a store (<c>agent_shop_create</c>).</summary>
	public Task<LiqPayResponse<LiqPayShopKeys>> CreateStoreAsync(LiqPayShopRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PartnersApi.CreateStore(_transport.Pack(LiqPayOperations.AgentShopCreate, request), cancellationToken));

	/// <summary>Changes a store (<c>agent_shop_edit</c>).</summary>
	public Task<LiqPayResponse<LiqPayShopKeys>> UpdateStoreAsync(LiqPayShopRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PartnersApi.UpdateStore(_transport.Pack(LiqPayOperations.AgentShopEdit, request), cancellationToken));

	/// <summary>Registers a company with its documents (<c>agent_shop_register</c>).</summary>
	public Task<LiqPayResponse<LiqPayShopKeys>> RegisterStoreAsync(LiqPayShopRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PartnersApi.RegisterStore(_transport.Pack(LiqPayOperations.AgentShopRegister, request), cancellationToken));

	/// <summary>The merchant category codes (<c>agent_info_mcc_codes</c>).</summary>
	public Task<LiqPayResponse<LiqPayMccCodes>> ListMccCodesAsync(LiqPayMccCodesRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PartnersApi.ListMccCodes(_transport.Pack(LiqPayOperations.AgentInfoMccCodes, request), cancellationToken));

	/// <summary>The documents a merchant category code requires (<c>agent_info_mcc_docs</c>).</summary>
	public Task<LiqPayResponse<LiqPayMccDocuments>> ListMccDocumentsAsync(LiqPayMccDocumentsRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PartnersApi.ListMccDocuments(_transport.Pack(LiqPayOperations.AgentInfoMccDocs, request), cancellationToken));
}
