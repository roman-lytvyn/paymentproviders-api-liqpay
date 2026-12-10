using Newtonsoft.Json.Linq;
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
		_transport.SendAsync<LiqPayPayment>(LiqPayActions.Pay, request, cancellationToken);

	/// <summary>Blocks money on the card (<c>hold</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> HoldAsync(LiqPayCardPaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>(LiqPayActions.Hold, request, cancellationToken);

	/// <summary>Takes the blocked money (<c>hold_completion</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> CompleteHoldAsync(LiqPayHoldCompletionRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("hold_completion", request, cancellationToken);

	/// <summary>Takes money with a card token (<c>paytoken</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayByTokenAsync(LiqPayTokenPaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("paytoken", request, cancellationToken);

	/// <summary>A payment in cash at a terminal (<c>paycash</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayCashAsync(LiqPayCodePaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("paycash", request, cancellationToken);

	/// <summary>A payment the customer makes by scanning a QR code (<c>payqr</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PayByQrAsync(LiqPayCodePaymentRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("payqr", request, cancellationToken);

	/// <summary>Creates a QR code that can be printed (<c>staticQrCreate</c>).</summary>
	public Task<LiqPayResponse<LiqPayQrCode>> CreateStaticQrAsync(LiqPayStaticQrRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayQrCode>("staticQrCreate", request, cancellationToken);

	/// <summary>Prepares a payment the customer finishes in Privat24 (<c>payment_prepare</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> PrepareAsync(LiqPayPrepareRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("payment_prepare", request, cancellationToken);

	/// <summary>Checks a card for 3-D Secure before the payment (<c>mpi</c>).</summary>
	public Task<LiqPayResponse<LiqPayMpiResult>> CheckThreeDsAsync(LiqPayMpiRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayMpiResult>("mpi", request, cancellationToken);

	/// <summary>Checks a card without a payment (<c>cardverification</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> VerifyCardAsync(LiqPayCardVerificationRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("cardverification", request, cancellationToken);

	/// <summary>Confirms a payment that waits for 3-D Secure (<c>confirm</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> ConfirmAsync(string confirmToken, CancellationToken cancellationToken = default) =>
		Confirm(confirmToken, null, null, cancellationToken);

	/// <summary>Confirms a payment in the status <c>phone_verify</c> with the phone number of the customer.</summary>
	public Task<LiqPayResponse<LiqPayPayment>> ConfirmWithPhoneAsync(string confirmToken, string phone, CancellationToken cancellationToken = default) =>
		Confirm(confirmToken, "phone", Required(phone, nameof(phone)), cancellationToken);

	/// <summary>Confirms a payment in the status <c>otp_verify</c> with the one time password.</summary>
	public Task<LiqPayResponse<LiqPayPayment>> ConfirmWithOtpAsync(string confirmToken, string otp, CancellationToken cancellationToken = default) =>
		Confirm(confirmToken, "otp", Required(otp, nameof(otp)), cancellationToken);

	/// <summary>Confirms a payment in the status <c>cvv_verify</c> with the card's CVV.</summary>
	public Task<LiqPayResponse<LiqPayPayment>> ConfirmWithCvvAsync(string confirmToken, string cvv, CancellationToken cancellationToken = default) =>
		Confirm(confirmToken, "card_cvv", Required(cvv, nameof(cvv)), cancellationToken);

	/// <summary>
	/// The state of a payment (<c>status</c>). A found payment is a successful call whatever its status is; read
	/// <see cref="LiqPayResult.Status"/>.
	/// </summary>
	public Task<LiqPayResponse<LiqPayPayment>> GetStatusAsync(string orderId, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("status", Order(orderId),
			answer => answer["payment_id"] == null && LiqPayTransport.IsRefused(answer), LiqPayTransport.RequestUrl, cancellationToken);

	/// <summary>Returns money to the payer (<c>refund</c>).</summary>
	public Task<LiqPayResponse<LiqPayRefund>> RefundAsync(string orderId, decimal amount, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayRefund>("refund",
			new JObject { ["order_id"] = Required(orderId, nameof(orderId)), ["amount"] = amount }, cancellationToken);

	/// <summary>Adds information to a payment (<c>data</c>).</summary>
	public Task<LiqPayResponse<LiqPayPayment>> AddInfoAsync(string orderId, string info, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayPayment>("data",
			new JObject { ["order_id"] = Required(orderId, nameof(orderId)), ["info"] = Required(info, nameof(info)) }, cancellationToken);

	/// <summary>Sends the receipt of a payment by e-mail (<c>ticket</c>).</summary>
	/// <param name="orderId">Order of the payment.</param>
	/// <param name="email">Where to send the receipt.</param>
	/// <param name="paymentId">Id of one payment of the order.</param>
	/// <param name="language"><c>uk</c> or <c>en</c>.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<LiqPayResult>> SendReceiptAsync(string orderId, string email, long? paymentId = null,
		string? language = null, CancellationToken cancellationToken = default)
	{
		var request = new JObject { ["order_id"] = Required(orderId, nameof(orderId)), ["email"] = Required(email, nameof(email)) };
		if (paymentId != null)
			request["payment_id"] = paymentId.Value;
		if (language != null)
			request["language"] = language;
		return _transport.SendAsync<LiqPayResult>("ticket", request, cancellationToken);
	}

	private Task<LiqPayResponse<LiqPayPayment>> Confirm(string confirmToken, string? name, string? value, CancellationToken cancellationToken)
	{
		var request = new JObject { ["confirm_token"] = Required(confirmToken, nameof(confirmToken)) };
		if (name != null)
			request[name] = value;
		return _transport.SendAsync<LiqPayPayment>("confirm", request, cancellationToken);
	}

	internal static LiqPayOrderRequest Order(string orderId) => new() { OrderId = Required(orderId, nameof(orderId)) };

	internal static string Required(string value, string name) =>
		string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("A value is required.", name) : value;
}
