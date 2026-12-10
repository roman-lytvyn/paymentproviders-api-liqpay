using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Creates a token of a card.</summary>
public class LiqPayTokenCreateRequest : LiqPayRequest
{
	/// <summary>The token is used to take money.</summary>
	public bool IsDebit { get; set; }
	/// <summary>The token is used to pay money out to the card.</summary>
	public bool IsCredit { get; set; }
	/// <summary>Your id of the customer.</summary>
	/// <summary>When the token stops working; required by <c>token_create_unique</c>.</summary>
	[JsonConverter(typeof(UtcDateTimeConverter))]
	public DateTimeOffset? ExpiredDate { get; set; }
	public string? Customer { get; set; }
	public string? Card { get; set; }
	public string? CardExpMonth { get; set; }
	public string? CardExpYear { get; set; }
	public string? CardCvv { get; set; }
	/// <summary>Id of a card tokenised from a bank application.</summary>
	[JsonProperty("pushAccountReceipt")]
	public string? PushAccountReceipt { get; set; }
	/// <summary>Encrypted card data for a payment system token.</summary>
	[JsonProperty("pushdata")]
	public string? PushData { get; set; }
}

/// <summary>A payout. Name one receiver: a card, a card token or a bank account.</summary>
public class LiqPayPayoutRequest : LiqPaySenderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string Ip { get; set; } = null!;
	public string? ServerUrl { get; set; }
	public string? ReceiverCard { get; set; }
	public string? ReceiverCardToken { get; set; }
	public string? ReceiverAccount { get; set; }
	public string? ReceiverMfo { get; set; }
	public string? ReceiverOkpo { get; set; }
	public string? ReceiverCompany { get; set; }
	public string? ReceiverFirstName { get; set; }
	public string? ReceiverLastName { get; set; }
	public string? Taxed { get; set; }
	public string? Customer { get; set; }
	public string? Info { get; set; }
}

/// <summary>A transfer from a card. Name the card or its token.</summary>
public class LiqPayCardDebitRequest : LiqPaySenderRequest
{
	public decimal Amount { get; set; }
	public string Currency { get; set; } = null!;
	public string Description { get; set; } = null!;
	public string Phone { get; set; } = null!;
	public string? Card { get; set; }
	public string? CardExpMonth { get; set; }
	public string? CardExpYear { get; set; }
	public string? CardCvv { get; set; }
	public string? CardToken { get; set; }
	public string? Prepare { get; set; }
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }
	public string? ResultUrl { get; set; }
	public string? ServerUrl { get; set; }
	/// <summary><c>1</c> turns the test mode on.</summary>
	public string? Sandbox { get; set; }
	public string? MpiEci { get; set; }
	public string? MpiCres { get; set; }
}

/// <summary>The payments of a period.</summary>
public class LiqPayArchiveRequest : LiqPayRequest
{
	[JsonConverter(typeof(UnixTimeConverter), true)]
	public DateTimeOffset DateFrom { get; set; }

	[JsonConverter(typeof(UnixTimeConverter), true)]
	public DateTimeOffset DateTo { get; set; }
}

/// <summary>A register file of compensations. Give <see cref="CompensationId"/> or <see cref="Date"/>.</summary>
public class LiqPayRegisterFileRequest : LiqPayRequest
{
	public long? CompensationId { get; set; }
	/// <summary>Day of the payments, such as <c>2021-11-23</c>.</summary>
	public string? Date { get; set; }
	/// <summary>Kind of operations: <c>acquiring</c> (default), <c>p2p</c>, <c>p2pdebit</c> or <c>p2pcredit</c>.</summary>
	public string? Type { get; set; }
	/// <summary>See <see cref="LiqPayFormats"/>.</summary>
	public string? RespFormat { get; set; }
}

/// <summary>Creates or changes a store of a partner.</summary>
public class LiqPayShopRequest : LiqPayRequest
{
	/// <summary>Public key of the store to change.</summary>
	public string? MerchantPublicKey { get; set; }
	/// <summary>Name of the store.</summary>
	public string? Name { get; set; }
	public string? Description { get; set; }
	public string? Email { get; set; }
	public string? Phone { get; set; }
	/// <summary>Address of the store's site.</summary>
	public string? Site { get; set; }
	/// <summary>Account that receives the payments of the store.</summary>
	public string? Iban { get; set; }
	public string? Company { get; set; }
	public string? Okpo { get; set; }
	public string? MccCode { get; set; }
	public decimal? AmountProcentAgent { get; set; }
	public decimal? AmountStaticAgent { get; set; }
	public string? CurrencyStaticAgent { get; set; }
	public bool? CanReports { get; set; }
	public bool? CanCheckoutEdit { get; set; }
	public string? Logo { get; set; }
	public string? PublicPhone { get; set; }
	public string? LawOkpo { get; set; }
	public string? LawName { get; set; }
	public string? LawIban { get; set; }
	/// <summary>Contacts of the company: <c>phone</c>, <c>email</c>, <c>addressLineOne</c>, <c>city</c>.</summary>
	public dynamic? LawContacts { get; set; }
	/// <summary>Legal address of the company.</summary>
	public dynamic? LawAddress { get; set; }
	/// <summary>The head of the company: <c>name</c>, <c>inn</c>, <c>birth_date</c>, <c>citizenship</c>, <c>residency</c>.</summary>
	public dynamic? LawCtoInfo { get; set; }
	/// <summary>The beneficial owners.</summary>
	public dynamic? LawOwnersInfo { get; set; }
	/// <summary>The owners of a share, with <c>share_in_capital</c>.</summary>
	public dynamic? LawCoOwnersInfo { get; set; }
	public string? UrlSite { get; set; }
	public string? UrlAppIphone { get; set; }
	public string? UrlAppAndroid { get; set; }
	public string? Telegram { get; set; }
	public string? Viber { get; set; }
	public string? Instagram { get; set; }
	public string? Facebook { get; set; }
	/// <summary>Documents needed by the MCC, see <see cref="Services.PartnersService.ListMccDocumentsAsync"/>.</summary>
	public List<LiqPayShopDocument>? Docs { get; set; }
	/// <summary>Address that receives the status of the registration.</summary>
	public string? UrlCallbackStatus { get; set; }
}

/// <summary>A document of a store.</summary>
public class LiqPayShopDocument
{
	/// <summary>The file in base64.</summary>
	public string File { get; set; } = null!;
	public long? DocId { get; set; }
	public string Name { get; set; } = null!;
	public string FileName { get; set; } = null!;
}
