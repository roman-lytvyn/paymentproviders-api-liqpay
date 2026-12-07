using Newtonsoft.Json.Linq;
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
		_transport.SendAsync<LiqPayInvoice>("invoice_send", request, cancellationToken);

	/// <summary>Cancels an invoice (<c>invoice_cancel</c>).</summary>
	public Task<LiqPayResponse<LiqPayInvoice>> CancelAsync(string orderId, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayInvoice>("invoice_cancel", PaymentsService.Order(orderId), cancellationToken);

	/// <summary>
	/// The units of measure of invoice lines: <c>invoice_units_get_list</c>, or
	/// <c>invoice_units_get_list_by_lang</c> with a language.
	/// </summary>
	/// <param name="language"><c>uk</c> or <c>en</c>.</param>
	/// <param name="hideLanguageInNames">With a language, leaves the language out of the field names.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<Dictionary<string, dynamic>>> ListUnitsAsync(string? language = null, bool? hideLanguageInNames = null,
		CancellationToken cancellationToken = default)
	{
		var request = new JObject();
		if (language != null)
			request["language"] = language;
		if (hideLanguageInNames != null)
			request["hide_name_lang"] = hideLanguageInNames.Value;
		return _transport.SendAsync<Dictionary<string, dynamic>>(language == null ? "invoice_units_get_list" : "invoice_units_get_list_by_lang",
			request, cancellationToken);
	}
}
