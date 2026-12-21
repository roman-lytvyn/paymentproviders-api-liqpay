using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A payment, as returned by an operation, the status request and a callback.</summary>
public class LiqPayPayment : LiqPayResult
{
	public string? Action { get; set; }
	public long? PaymentId { get; set; }
	public long? TransactionId { get; set; }
	public string? OrderId { get; set; }
	public string? LiqpayOrderId { get; set; }
	public decimal? Amount { get; set; }
	public string? Currency { get; set; }
	public string? Description { get; set; }
	[JsonProperty("paytype")]
	public string? PayType { get; set; }
	public string? Type { get; set; }
	public int? Version { get; set; }
	public string? PublicKey { get; set; }
	public long? AcqId { get; set; }
	public decimal? AgentCommission { get; set; }
	public decimal? AmountBonus { get; set; }
	public decimal? AmountCredit { get; set; }
	public decimal? AmountDebit { get; set; }
	/// <summary>Compensation the payment belongs to.</summary>
	public long? CompensationId { get; set; }
	public decimal? AmountDebitTotal { get; set; }
	public decimal? CommissionCredit { get; set; }
	public decimal? CommissionDebit { get; set; }
	public decimal? ReceiverCommission { get; set; }
	public decimal? SenderBonus { get; set; }
	public decimal? SenderCommission { get; set; }
	public string? CurrencyCredit { get; set; }
	public string? CurrencyDebit { get; set; }
	public string? AuthcodeCredit { get; set; }
	public string? AuthcodeDebit { get; set; }
	public string? RrnCredit { get; set; }
	public string? RrnDebit { get; set; }
	public string? CreateDate { get; set; }
	public string? EndDate { get; set; }
	public string? CompletionDate { get; set; }
	public string? CardToken { get; set; }
	public string? Customer { get; set; }
	public string? Ip { get; set; }
	public string? Info { get; set; }
	[JsonProperty("is_3ds")]
	public bool? Is3Ds { get; set; }
	public string? SenderCardBank { get; set; }
	public string? SenderCardCountry { get; set; }
	[JsonProperty("sender_card_mask2")]
	public string? SenderCardMask { get; set; }
	public string? SenderCardType { get; set; }
	public string? SenderFirstName { get; set; }
	public string? SenderLastName { get; set; }
	public string? SenderPhone { get; set; }
	public string? SenderIban { get; set; }
	public decimal? RefundAmount { get; set; }
	public string? RefundDateLast { get; set; }
	public string? WaitReserveStatus { get; set; }
	[JsonProperty("verifycode")]
	public string? VerifyCode { get; set; }
	/// <summary>Address of the QR code of a payment by QR.</summary>
	public string? QrCode { get; set; }
	/// <summary>Where to send the customer to.</summary>
	public string? RedirectTo { get; set; }
	/// <summary>Sent back to confirm the payment.</summary>
	public string? ConfirmToken { get; set; }
	public string? ConfirmPhone { get; set; }
	public string? Token { get; set; }
	public string? MpiEci { get; set; }
	public string? MpiCres { get; set; }
}
