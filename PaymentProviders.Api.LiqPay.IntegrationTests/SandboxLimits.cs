namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>Operations no test can call successfully with a sandbox store, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "The customer has to finish the payment on LiqPay's side (a scanned QR code, cash at a terminal or Privat24), which no API call can do.",
			"paycash",
			"payqr",
			"payment_prepare");

		Add(reasons, "Needs a payment that waits for a confirmation, which the sandbox test cards never produce.",
			"confirm");

		Add(reasons, "Needs a store enabled for payouts and card debits, which LiqPay turns on per company.",
			"p2pcredit",
			"p2pdebit");

		Add(reasons, "Needs a store enabled for card tokens, which LiqPay turns on per company.",
			"token_create",
			"token_create_unique",
			"token_update",
			"paytoken");

		Add(reasons, "Needs a store enabled for 3-D Secure checks through the API, which LiqPay turns on per company.",
			"mpi");

		Add(reasons, "Needs a store with a compensation register, which exists only after real money has been settled.",
			"reports_compensation",
			"register",
			"reports_compensation_file",
			"reports_compensation_file_status");

		Add(reasons, "Needs a partner (agent) account, which is a contract with LiqPay and not a sandbox store.",
			"agent_info_merchant",
			"agent_info_user",
			"agent_shop_create",
			"agent_shop_edit",
			"agent_shop_register",
			"agent_info_mcc_codes",
			"agent_info_mcc_docs");

		Add(reasons, "Needs a store enabled for static QR codes, which LiqPay turns on per company.",
			"staticQrCreate");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
