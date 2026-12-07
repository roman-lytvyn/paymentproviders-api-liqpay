using PaymentProviders.Api.Core;
using PaymentProviders.Api.LiqPay.Services;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay;

/// <summary>
/// Entry point of the LiqPay API. Every call returns a <see cref="LiqPayResponse{T}"/> and does not throw for API
/// errors. Create it once and share it.
/// </summary>
public sealed class LiqPayApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Keys of the store and client options.</param>
	/// <param name="logger">Receives every request and response, including card data.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public LiqPayApiClient(LiqPayApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.PublicKey))
			throw new ArgumentException("PublicKey is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.PrivateKey))
			throw new ArgumentException("PrivateKey is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler);
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.LiqPay", typeof(LiqPayApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		var transport = new LiqPayTransport(settings, httpClient);
		Checkout = new CheckoutService(transport);
		Payments = new PaymentsService(transport);
		Subscriptions = new SubscriptionsService(transport);
		Invoices = new InvoicesService(transport);
		Tokens = new TokensService(transport);
		Transfers = new TransfersService(transport);
		Reports = new ReportsService(transport);
		Partners = new PartnersService(transport);
		Requests = new RequestsService(transport);
	}

	/// <summary>LiqPay's own payment page.</summary>
	public CheckoutService Checkout { get; }

	/// <summary>Card, token, wallet, cash and QR payments, holds, confirmations, refunds, status and receipts.</summary>
	public PaymentsService Payments { get; }

	/// <summary>Regular payments.</summary>
	public SubscriptionsService Subscriptions { get; }

	/// <summary>Invoices sent to a customer.</summary>
	public InvoicesService Invoices { get; }

	/// <summary>Card tokens.</summary>
	public TokensService Tokens { get; }

	/// <summary>Payouts to cards and accounts, and transfers from a card.</summary>
	public TransfersService Transfers { get; }

	/// <summary>Payment archive and compensation registers.</summary>
	public ReportsService Reports { get; }

	/// <summary>Stores an agent creates and manages.</summary>
	public PartnersService Partners { get; }

	/// <summary>Any other action of the LiqPay API.</summary>
	public RequestsService Requests { get; }

	/// <summary>Creates a client from the public and private key of a store.</summary>
	public static LiqPayApiClient Create(string publicKey, string privateKey) =>
		new(new LiqPayApiSettings { PublicKey = publicKey, PrivateKey = privateKey });
}
