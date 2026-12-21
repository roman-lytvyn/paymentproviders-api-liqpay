namespace PaymentProviders.Api.LiqPay.Transport;

/// <summary>The <c>action</c> values of the API operations the services call.</summary>
internal static class LiqPayOperations
{
	public const string HoldCompletion = "hold_completion";
	public const string PayByToken = "paytoken";
	public const string PayCash = "paycash";
	public const string PayByQr = "payqr";
	public const string StaticQrCreate = "staticQrCreate";
	public const string PaymentPrepare = "payment_prepare";
	public const string Mpi = "mpi";
	public const string CardVerification = "cardverification";
	public const string Confirm = "confirm";
	public const string Status = "status";
	public const string Refund = "refund";
	public const string Data = "data";
	public const string Ticket = "ticket";

	public const string SubscribeUpdate = "subscribe_update";
	public const string Unsubscribe = "unsubscribe";

	public const string InvoiceSend = "invoice_send";
	public const string InvoiceCancel = "invoice_cancel";
	public const string InvoiceUnits = "invoice_units_get_list";
	public const string InvoiceUnitsByLanguage = "invoice_units_get_list_by_lang";

	public const string TokenCreate = "token_create";
	public const string TokenCreateUnique = "token_create_unique";
	public const string TokenUpdate = "token_update";

	public const string PayOut = "p2pcredit";
	public const string DebitCard = "p2pdebit";

	public const string Reports = "reports";
	public const string ReportsCompensation = "reports_compensation";
	public const string Register = "register";
	public const string RegisterFile = "reports_compensation_file";
	public const string RegisterFileStatus = "reports_compensation_file_status";

	public const string AgentInfoMerchant = "agent_info_merchant";
	public const string AgentInfoUser = "agent_info_user";
	public const string AgentShopCreate = "agent_shop_create";
	public const string AgentShopEdit = "agent_shop_edit";
	public const string AgentShopRegister = "agent_shop_register";
	public const string AgentInfoMccCodes = "agent_info_mcc_codes";
	public const string AgentInfoMccDocs = "agent_info_mcc_docs";
}
