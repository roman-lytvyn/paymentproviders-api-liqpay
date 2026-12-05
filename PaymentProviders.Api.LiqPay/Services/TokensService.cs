using Newtonsoft.Json.Linq;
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
		_transport.SendAsync<LiqPayCardToken>("token_create", request, cancellationToken);

	/// <summary>Creates a unique token (<c>token_create_unique</c>).</summary>
	public Task<LiqPayResponse<LiqPayCardToken>> CreateUniqueAsync(LiqPayTokenCreateRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayCardToken>("token_create_unique", request, cancellationToken);

	/// <summary>Suspends, resumes or deletes a token (<c>token_update</c>).</summary>
	/// <param name="cardToken">The token.</param>
	/// <param name="tokenAction">See <see cref="LiqPayTokenActions"/>.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<LiqPayCardToken>> UpdateAsync(string cardToken, string tokenAction, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayCardToken>("token_update", new JObject
		{
			["card_token"] = PaymentsService.Required(cardToken, nameof(cardToken)),
			["card_token_action"] = PaymentsService.Required(tokenAction, nameof(tokenAction))
		}, cancellationToken);
}
