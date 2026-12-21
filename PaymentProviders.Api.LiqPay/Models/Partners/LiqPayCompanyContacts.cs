using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Contacts or the address of a company of a store.</summary>
public class LiqPayCompanyContacts
{
	public string? Phone { get; set; }
	public string? Email { get; set; }

	[JsonProperty("addressLineOne")]
	public string? AddressLineOne { get; set; }

	public string? City { get; set; }
}
