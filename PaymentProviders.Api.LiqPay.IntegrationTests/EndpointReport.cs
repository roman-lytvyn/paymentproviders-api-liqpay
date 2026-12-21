namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>
/// After a run, writes one line per operation of the client: <c>OK</c> (LiqPay accepted a call), <c>REFUSED</c> or
/// <c>NOT-RUN</c> (listed in <see cref="SandboxLimits"/> with the reason), <c>MISSING</c> (no result and no reason) or
/// <c>STALE</c> (listed as a limit although a call succeeded). The pipeline fails on the last two. The report goes to
/// the file named by <c>ENDPOINT_REPORT</c>, or next to the test assembly.
/// </summary>
[SetUpFixture]
public class EndpointReport
{
	/// <summary>Every <c>action</c> the client sends. The payment page needs no call, so it is not listed.</summary>
	public static IReadOnlyList<string> AllEndpoints { get; } = new[]
	{
		"pay", "hold", "hold_completion", "paytoken", "paycash", "payqr", "staticQrCreate", "payment_prepare", "mpi",
		"cardverification", "confirm", "status", "refund", "data", "ticket",
		"subscribe", "subscribe_update", "unsubscribe",
		"invoice_send", "invoice_cancel", "invoice_units_get_list", "invoice_units_get_list_by_lang",
		"token_create", "token_create_unique", "token_update",
		"p2pcredit", "p2pdebit",
		"reports", "reports_compensation", "register", "reports_compensation_file", "reports_compensation_file_status",
		"agent_info_merchant", "agent_info_user", "agent_shop_create", "agent_shop_edit", "agent_shop_register",
		"agent_info_mcc_codes", "agent_info_mcc_docs"
	}.OrderBy(action => action, StringComparer.Ordinal).ToList();

	[OneTimeTearDown]
	public void Write()
	{
		if (EndpointRecorder.Calls.IsEmpty)
			return;

		var statuses = EndpointRecorder.Calls.ToLookup(call => call.Action, call => call.Status);

		var lines = AllEndpoints.Select(endpoint =>
		{
			var succeeded = statuses[endpoint].Any(status => status is >= 200 and < 300);
			var seen = statuses[endpoint].Any() ? " [" + string.Join(",", statuses[endpoint].Distinct().OrderBy(s => s)) + "]" : "";
			if (SandboxLimits.Reasons.TryGetValue(endpoint, out var reason))
				return $"{(succeeded ? "STALE" : seen.Length > 0 ? "REFUSED" : "NOT-RUN")} {endpoint}{seen} - {reason}";
			return $"{(succeeded ? "OK" : "MISSING")} {endpoint}{seen}";
		}).ToList();

		var totals = lines.GroupBy(line => line.Split(' ')[0]).Select(group => $"{group.Key} {group.Count()}");
		lines.Insert(0, $"# {AllEndpoints.Count} endpoints: {string.Join(", ", totals)}");

		var path = Environment.GetEnvironmentVariable("ENDPOINT_REPORT");
		if (string.IsNullOrWhiteSpace(path))
			path = Path.Combine(AppContext.BaseDirectory, "endpoints.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllLines(path, lines);
	}
}
