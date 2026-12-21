using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The head of a company, or one of its owners.</summary>
public class LiqPayCompanyPerson
{
	public string? Name { get; set; }

	/// <summary>Tax number of the person.</summary>
	public string? Inn { get; set; }

	/// <summary>Date of birth, such as <c>1980-01-31</c>.</summary>
	public string? BirthDate { get; set; }

	public string? Citizenship { get; set; }
	public string? Residency { get; set; }

	/// <summary>Share of the person in the capital, for a co-owner.</summary>
	public decimal? ShareInCapital { get; set; }
}
