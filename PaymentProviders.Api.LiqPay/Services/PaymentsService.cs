using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Payments made from your server.</summary>
public class PaymentsService
{
	private readonly LiqPayTransport _transport;

	internal PaymentsService(LiqPayTransport transport) => _transport = transport;

	/// <summary>Takes money with card data or a wallet token (<c>pay</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayAsync(LiqPayCardPaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.Pay(_transport.Pack(LiqPayActions.Pay, request), cancellationToken));

	/// <summary>Blocks money on the card (<c>hold</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> HoldAsync(LiqPayCardPaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.Hold(_transport.Pack(LiqPayActions.Hold, request), cancellationToken));

	/// <summary>Takes the blocked money (<c>hold_completion</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> CompleteHoldAsync(LiqPayHoldCompletionRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.CompleteHold(_transport.Pack(LiqPayOperations.HoldCompletion, request), cancellationToken));

	/// <summary>Takes money with a card token (<c>paytoken</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayByTokenAsync(LiqPayTokenPaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.PayByToken(_transport.Pack(LiqPayOperations.PayByToken, request), cancellationToken));

	/// <summary>A payment in cash at a terminal (<c>paycash</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayCashAsync(LiqPayCodePaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.PayCash(_transport.Pack(LiqPayOperations.PayCash, request), cancellationToken));

	/// <summary>A payment the customer makes by scanning a QR code (<c>payqr</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayByQrAsync(LiqPayCodePaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.PayByQr(_transport.Pack(LiqPayOperations.PayByQr, request), cancellationToken));

	/// <summary>Creates a QR code that can be printed (<c>staticQrCreate</c>).</summary>
	public Task<LiqPayResponse<LiqPayQrCode>> CreateStaticQrAsync(LiqPayStaticQrRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.CreateStaticQr(_transport.Pack(LiqPayOperations.StaticQrCreate, request), cancellationToken));

	/// <summary>Prepares a payment the customer finishes in Privat24 (<c>payment_prepare</c>).</summary>
	public Task<LiqPayResponse<LiqPayPreparedPayment>> PrepareAsync(LiqPayPrepareRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.Prepare(_transport.Pack(LiqPayOperations.PaymentPrepare, request), cancellationToken));

	/// <summary>Checks a card for 3-D Secure before the payment (<c>mpi</c>).</summary>
	public Task<LiqPayResponse<LiqPayMpiResult>> CheckThreeDsAsync(LiqPayMpiRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.CheckThreeDs(_transport.Pack(LiqPayOperations.Mpi, request), cancellationToken));

	/// <summary>Checks a card without a payment (<c>cardverification</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> VerifyCardAsync(LiqPayCardVerificationRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.VerifyCard(_transport.Pack(LiqPayOperations.CardVerification, request), cancellationToken));

	/// <summary>Confirms a payment that waits for the customer (<c>confirm</c>): 3-D Secure, phone number, one time password or CVV, as its status asks.</summary>
	public Task<LiqPayResponse<LiqPayPayment>> ConfirmAsync(LiqPayConfirmRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.Confirm(_transport.Pack(LiqPayOperations.Confirm, request), cancellationToken));

	/// <summary>
	/// The state of a payment (<c>status</c>). A found payment is a successful call whatever its status is; read
	/// <see cref="LiqPayResult.Status"/>.
	/// </summary>
	public Task<LiqPayResponse<LiqPayPayment>> GetStatusAsync(LiqPayOrderRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.GetStatus(_transport.Pack(LiqPayOperations.Status, request), cancellationToken),
			payment => payment.PaymentId == null && LiqPayTransport.IsRefused(payment));

	/// <summary>Returns money to the payer (<c>refund</c>).</summary>
	public Task<LiqPayResponse<LiqPayRefund>> RefundAsync(LiqPayRefundRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.Refund(_transport.Pack(LiqPayOperations.Refund, request), cancellationToken));

	/// <summary>Adds information to a payment (<c>data</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> AddInfoAsync(LiqPayPaymentInfoRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.AddInfo(_transport.Pack(LiqPayOperations.Data, request), cancellationToken));

	/// <summary>Sends the receipt of a payment by e-mail (<c>ticket</c>).</summary>
	public Task<LiqPayResponse<LiqPayResult>> SendReceiptAsync(LiqPayReceiptRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.PaymentsApi.SendReceipt(_transport.Pack(LiqPayOperations.Ticket, request), cancellationToken));
}
