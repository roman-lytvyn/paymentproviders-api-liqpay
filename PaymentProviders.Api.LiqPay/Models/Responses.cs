using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>An answer of LiqPay.</summary>
public class LiqPayResult
{
	/// <summary><c>ok</c> or <c>success</c> when the request is accepted, <c>error</c> otherwise.</summary>
	public string? Result { get; set; }
	/// <summary>See <see cref="LiqPayStatuses"/> for a payment.</summary>
	public string? Status { get; set; }
	public string? ErrCode { get; set; }
	public string? ErrDescription { get; set; }

	/// <summary>The fields of the answer that have no property here.</summary>
	[JsonExtensionData]
	public IDictionary<string, dynamic> AdditionalParameters { get; } = new Dictionary<string, dynamic>();
}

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
	/// <summary>Where to send the customer to.</summary>
	public string? RedirectTo { get; set; }
	/// <summary>Sent back to confirm the payment.</summary>
	public string? ConfirmToken { get; set; }
	public string? ConfirmPhone { get; set; }
	public string? Token { get; set; }
	public string? MpiEci { get; set; }
	public string? MpiCres { get; set; }
}

/// <summary>The result of the card check of 3-D Secure.</summary>
public class LiqPayMpiResult : LiqPayPayment
{
	public string? MpiVersion { get; set; }
	/// <summary><c>Y</c> or <c>A</c>: no further check; <c>C</c>: show <see cref="MpiForm"/>; <c>N</c>: refused.</summary>
	public string? MpiStatus { get; set; }
	public string? MpiForm { get; set; }
	public string? MpiReqUrl { get; set; }
	public string? MpiReqPareq { get; set; }
	public string? MpiReqMd { get; set; }
}

/// <summary>The result of a refund.</summary>
public class LiqPayRefund : LiqPayResult
{
	public string? Action { get; set; }
	public long? PaymentId { get; set; }
	public bool? WaitAmount { get; set; }
}

/// <summary>An invoice.</summary>
public class LiqPayInvoice : LiqPayResult
{
	public long? Id { get; set; }
	public long? InvoiceId { get; set; }
	public string? Action { get; set; }
	public string? OrderId { get; set; }
	public decimal? Amount { get; set; }
	public string? Currency { get; set; }
	public string? Description { get; set; }
	/// <summary>Link to the invoice.</summary>
	public string? Href { get; set; }
	public string? ReceiverType { get; set; }
	public string? ReceiverValue { get; set; }
	public string? Token { get; set; }
}

/// <summary>A static QR code.</summary>
public class LiqPayQrCode : LiqPayResult
{
	public long? Id { get; set; }
	public long? ShopId { get; set; }
	public decimal? Amount { get; set; }
	public string? Currency { get; set; }
	public string? Description { get; set; }
	[JsonProperty("qrdata")]
	public string? QrData { get; set; }
	public string? Url { get; set; }
	public string? CreateDate { get; set; }
	public string? FinalDate { get; set; }
}

/// <summary>A card token.</summary>
public class LiqPayCardToken : LiqPayResult
{
	public string? CardToken { get; set; }
	/// <summary>The token of the payment system.</summary>
	public LiqPayNetworkToken? CardTokenInfo { get; set; }
	public string? Decision { get; set; }
}

/// <summary>A token of a payment system.</summary>
public class LiqPayNetworkToken
{
	[JsonProperty("tokenRef")]
	public string? TokenRef { get; set; }
	[JsonProperty("tokenSuffix")]
	public string? TokenSuffix { get; set; }
	[JsonProperty("tokenExpDate")]
	public string? TokenExpDate { get; set; }
	/// <summary><c>INACTIVE</c>, <c>ACTIVE</c>, <c>SUSPENDED</c> or <c>DELETED</c>.</summary>
	public string? Status { get; set; }
}

/// <summary>The payment archive or the compensations of a day.</summary>
public class LiqPayList : LiqPayResult
{
	public List<Dictionary<string, dynamic>>? Data { get; set; }
}

/// <summary>A register file that is prepared.</summary>
public class LiqPayRegisterFile : LiqPayResult
{
	public string? RegisterToken { get; set; }
}

/// <summary>A store of a company, as seen by an agent.</summary>
public class LiqPayMerchant : LiqPayResult
{
	public string? PublicKey { get; set; }
	public string? Name { get; set; }
	public string? CompanyName { get; set; }
	public string? Description { get; set; }
	public string? Email { get; set; }
	public string? Phone { get; set; }
	public string? PublicPhone { get; set; }
	public string? Url { get; set; }
	public string? Logo { get; set; }
	public string? Category { get; set; }
	public string? Mcc { get; set; }
	public string? Mfo { get; set; }
	public string? Okpo { get; set; }
	public string? Role { get; set; }
	public string? Blocked { get; set; }
	public string? StatusDescription { get; set; }
	public string? RefundNumber { get; set; }
	public string? RefundWay { get; set; }
	public string? CreateDate { get; set; }
	public string? UpdateDate { get; set; }
	public string? Link { get; set; }
}

/// <summary>The keys and state of a store an agent created or changed.</summary>
public class LiqPayShopKeys : LiqPayResult
{
	public string? PublicKey { get; set; }
	public string? PrivateKey { get; set; }
	/// <summary>State of a registration; <c>5</c> is an activated company.</summary>
	public int? ActivationStatus { get; set; }
	public string? Description { get; set; }
}

/// <summary>The merchant category codes.</summary>
public class LiqPayMccCodes : LiqPayResult
{
	public List<LiqPayMccCode>? MccCodes { get; set; }
}

/// <summary>A merchant category code or a category of codes.</summary>
public class LiqPayMccCode
{
	public long? Id { get; set; }
	public int? MccCode { get; set; }
	public string? Name { get; set; }
	public long? ParentId { get; set; }
}

/// <summary>The documents a merchant category code requires.</summary>
public class LiqPayMccDocuments : LiqPayResult
{
	public List<LiqPayMccDocument>? ExpectedDocs { get; set; }
}

/// <summary>A required document.</summary>
public class LiqPayMccDocument
{
	public long? DocId { get; set; }
	public string? DocType { get; set; }
	public string? Name { get; set; }
	public string? Description { get; set; }
	public dynamic? AltDocs { get; set; }
}
