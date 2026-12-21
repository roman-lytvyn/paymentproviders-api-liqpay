namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>Operations no test can call successfully with a sandbox store, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "LiqPay refuses it in sandbox mode with the error sandbox_action_not_allowed.",
			"paycash");

		Add(reasons, "LiqPay refuses to verify any sandbox test card when a token is created (err_payment_auth), so no token exists to pay with.",
			"token_create",
			"token_create_unique",
			"paytoken");

		Add(reasons, "The sandbox store has no payout settings (err_b2c_settings); LiqPay sets them up per company.",
			"p2pcredit");

		Add(reasons, "The sandbox store has no terminal for card debits (err_terminal_notfound); LiqPay sets it up per company.",
			"p2pdebit");

		Add(reasons, "LiqPay answers token_not_found for the token of a requested register file; the file is only produced for a store with compensations.",
			"reports_compensation_file_status");

		Add(reasons, "The sandbox store is no partner (agent) account; LiqPay answers err_access.",
			"agent_info_merchant",
			"agent_info_user",
			"agent_shop_create",
			"agent_shop_edit",
			"agent_shop_register");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
