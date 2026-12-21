using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Card tokens. Pay with a token through <see cref="PaymentsService.PayByTokenAsync"/>.</summary>
public class TokensService
{
	private readonly LiqPayTransport _transport;

	internal TokensService(LiqPayTransport transport) => _transport = transport;

	/// <summary>Creates a token (<c>token_create</c>).</summary>
	public Task<LiqPayResponse<LiqPayCardToken>> CreateAsync(LiqPayTokenCreateRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.TokensApi.Create(request.For(LiqPayOperations.TokenCreate), cancellationToken));

	/// <summary>Creates a unique token (<c>token_create_unique</c>).</summary>
	public Task<LiqPayResponse<LiqPayCardToken>> CreateUniqueAsync(LiqPayTokenCreateRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.TokensApi.CreateUnique(request.For(LiqPayOperations.TokenCreateUnique), cancellationToken));

	/// <summary>Suspends, resumes or deletes a token (<c>token_update</c>).</summary>
	public Task<LiqPayResponse<LiqPayCardToken>> UpdateAsync(LiqPayTokenUpdateRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.TokensApi.Update(request.For(LiqPayOperations.TokenUpdate), cancellationToken));
}
