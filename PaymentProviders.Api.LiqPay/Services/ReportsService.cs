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
	public Task<LiqPayResponse<LiqPayTransactionList>> GetPaymentsAsync(LiqPayArchiveRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.ReportsApi.GetPayments(request.For(LiqPayOperations.Reports), cancellationToken));

	/// <summary>The compensations of a day, or the transactions of one compensation (<c>reports_compensation</c>).</summary>
	public Task<LiqPayResponse<LiqPayTransactionList>> GetCompensationsAsync(LiqPayCompensationRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.ReportsApi.GetCompensations(request.For(LiqPayOperations.ReportsCompensation), cancellationToken));

	/// <summary>The transactions of a day with their compensation amounts (<c>register</c>).</summary>
	public Task<LiqPayResponse<LiqPayTransactionList>> GetRegisterAsync(LiqPayRegisterRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.ReportsApi.GetRegister(request.For(LiqPayOperations.Register), cancellationToken));

	/// <summary>Asks for a register file and answers with its token (<c>reports_compensation_file</c>).</summary>
	public Task<LiqPayResponse<LiqPayRegisterFile>> RequestRegisterFileAsync(LiqPayRegisterFileRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.ReportsApi.RequestRegisterFile(request.For(LiqPayOperations.RegisterFile), cancellationToken));

	/// <summary>The state of a register file (<c>reports_compensation_file_status</c>).</summary>
	public Task<LiqPayResponse<LiqPayRegisterFile>> GetRegisterFileStatusAsync(LiqPayRegisterFileStatusRequest request, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.ReportsApi.GetRegisterFileStatus(request.For(LiqPayOperations.RegisterFileStatus), cancellationToken));
}
