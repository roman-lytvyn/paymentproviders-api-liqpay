using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Services;

/// <summary>The payment archive and the compensation registers.</summary>
/// <remarks>The lists are read as JSON. An answer in CSV or XML is returned as the message of the error.</remarks>
public class ReportsService
{
	private readonly LiqPayTransport _transport;

	internal ReportsService(LiqPayTransport transport) => _transport = transport;

	/// <summary>The payments of a period (<c>reports</c>).</summary>
	public Task<LiqPayResponse<LiqPayList>> GetPaymentsAsync(LiqPayArchiveRequest request, CancellationToken cancellationToken = default)
	{
		var body = JObject.FromObject(request ?? throw new ArgumentNullException(nameof(request)), LiqPayJson.Serializer);
		body["resp_format"] = LiqPayFormats.Json;
		return _transport.SendAsync<LiqPayList>("reports", body, cancellationToken);
	}

	/// <summary>The compensations of a day (<c>reports_compensation</c>).</summary>
	/// <param name="date">The day, such as <c>2021-11-23</c>.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<LiqPayList>> GetCompensationsAsync(string date, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayList>("reports_compensation", new JObject
		{
			["date"] = PaymentsService.Required(date, nameof(date)),
			["resp_format"] = LiqPayFormats.Json
		}, cancellationToken);

	/// <summary>The transactions of one compensation (<c>reports_compensation</c>).</summary>
	public Task<LiqPayResponse<LiqPayList>> GetCompensationAsync(long compensationId, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayList>("reports_compensation", new JObject
		{
			["compensation_id"] = compensationId,
			["resp_format"] = LiqPayFormats.Json
		}, cancellationToken);

	/// <summary>The transactions of a day with their compensation amounts (<c>register</c>).</summary>
	/// <param name="date">The day, such as <c>2021-11-23</c>.</param>
	/// <param name="cancellationToken">Cancels the call.</param>
	public Task<LiqPayResponse<LiqPayList>> GetRegisterAsync(string date, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayList>("register", new JObject
		{
			["date"] = PaymentsService.Required(date, nameof(date)),
			["format"] = LiqPayFormats.Json
		}, cancellationToken);

	/// <summary>Asks for a register file and answers with its token (<c>reports_compensation_file</c>).</summary>
	public Task<LiqPayResponse<LiqPayRegisterFile>> RequestRegisterFileAsync(LiqPayRegisterFileRequest request,
		CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayRegisterFile>("reports_compensation_file", request, cancellationToken);

	/// <summary>The state of a register file (<c>reports_compensation_file_status</c>).</summary>
	public Task<LiqPayResponse<LiqPayRegisterFile>> GetRegisterFileStatusAsync(string registerToken, CancellationToken cancellationToken = default) =>
		_transport.SendAsync<LiqPayRegisterFile>("reports_compensation_file_status",
			new JObject { ["register_token"] = PaymentsService.Required(registerToken, nameof(registerToken)) }, cancellationToken);
}
