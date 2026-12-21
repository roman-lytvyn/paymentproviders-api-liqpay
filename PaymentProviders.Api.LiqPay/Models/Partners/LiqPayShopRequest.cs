namespace PaymentProviders.Api.LiqPay.Models;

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
	public LiqPayCompanyContacts? LawContacts { get; set; }
	/// <summary>Legal address of the company.</summary>
	public LiqPayCompanyContacts? LawAddress { get; set; }
	/// <summary>The head of the company: <c>name</c>, <c>inn</c>, <c>birth_date</c>, <c>citizenship</c>, <c>residency</c>.</summary>
	public LiqPayCompanyPerson? LawCtoInfo { get; set; }
	/// <summary>The beneficial owners.</summary>
	public List<LiqPayCompanyPerson>? LawOwnersInfo { get; set; }
	/// <summary>The owners of a share, with <c>share_in_capital</c>.</summary>
	public List<LiqPayCompanyPerson>? LawCoOwnersInfo { get; set; }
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
