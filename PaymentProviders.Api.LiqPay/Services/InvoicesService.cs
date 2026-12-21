using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>Invoices sent to a customer.</summary>
public class InvoicesService
{
	private readonly LiqPayTransport _transport;

	internal InvoicesService(LiqPayTransport transport) => _transport = transport;

	/// <summary>Creates and sends an invoice (<c>invoice_send</c>).</summary>
	public Task<LiqPayResponse<LiqPayInvoice>> SendAsync(LiqPayInvoiceRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.InvoicesApi.Send(request.For(LiqPayOperations.InvoiceSend), cancellationToken));

	/// <summary>Cancels an invoice (<c>invoice_cancel</c>).</summary>
	public Task<LiqPayResponse<LiqPayInvoice>> CancelAsync(LiqPayOrderRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.InvoicesApi.Cancel(request.For(LiqPayOperations.InvoiceCancel), cancellationToken));

	/// <summary>The units of measure of invoice lines.</summary>
	public Task<LiqPayResponse<LiqPayUnitList>> ListUnitsAsync(CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.InvoicesApi.ListUnits(new LiqPayUnitsRequest().For(LiqPayOperations.InvoiceUnits), cancellationToken));

	/// <summary>The units of measure of invoice lines with names in the <see cref="LiqPayRequest.Language"/> of the request.</summary>
	public Task<LiqPayResponse<LiqPayUnitList>> ListUnitsByLanguageAsync(LiqPayUnitsRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.InvoicesApi.ListUnitsByLanguage(request.For(LiqPayOperations.InvoiceUnitsByLanguage), cancellationToken));
}
