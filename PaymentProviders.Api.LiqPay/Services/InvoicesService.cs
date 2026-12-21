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
		_transport.SendAsync(_transport.InvoicesApi.Send(_transport.Pack(LiqPayOperations.InvoiceSend, request), cancellationToken));

	/// <summary>Cancels an invoice (<c>invoice_cancel</c>).</summary>
	public Task<LiqPayResponse<LiqPayInvoice>> CancelAsync(LiqPayOrderRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.InvoicesApi.Cancel(_transport.Pack(LiqPayOperations.InvoiceCancel, request), cancellationToken));

	/// <summary>
	/// The units of measure of invoice lines: <c>invoice_units_get_list</c>, or <c>invoice_units_get_list_by_lang</c>
	/// when <see cref="LiqPayRequest.Language"/> is set.
	/// </summary>
	public Task<LiqPayResponse<LiqPayUnitList>> ListUnitsAsync(LiqPayUnitsRequest? request = null, CancellationToken cancellationToken = default)
	{
		request ??= new LiqPayUnitsRequest();
		return _transport.SendAsync(_transport.InvoicesApi.ListUnits(
			_transport.Pack(request.Language == null ? LiqPayOperations.InvoiceUnits : LiqPayOperations.InvoiceUnitsByLanguage, request), cancellationToken));
	}
}
