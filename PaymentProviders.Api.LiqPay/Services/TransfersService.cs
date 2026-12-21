using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Transfers to and from cards.</summary>
public class TransfersService
{
	private readonly LiqPayTransport _transport;

	internal TransfersService(LiqPayTransport transport) => _transport = transport;

	/// <summary>Pays money out to a card or an account (<c>p2pcredit</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayOutAsync(LiqPayPayoutRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.TransfersApi.PayOut(_transport.Pack(LiqPayOperations.PayOut, request), cancellationToken));

	/// <summary>Transfers money from a card (<c>p2pdebit</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> DebitCardAsync(LiqPayCardDebitRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.TransfersApi.DebitCard(_transport.Pack(LiqPayOperations.DebitCard, request), cancellationToken));
}
