namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A unit of measure of an invoice line.</summary>
public class LiqPayUnit
{
	public long? Id { get; set; }

	/// <summary>Name in the requested language.</summary>
	public string? FullName { get; set; }

	/// <summary>Short name in the requested language.</summary>
	public string? ShortName { get; set; }

	public string? FullNameEn { get; set; }
	public string? FullNameUk { get; set; }
	public string? ShortNameEn { get; set; }
	public string? ShortNameUk { get; set; }

	/// <summary>Code of the unit in the classifier.</summary>
	public string? Unitcode { get; set; }

	/// <summary>Id of the unit in the fiscal service.</summary>
	public long? RroUnitId { get; set; }
}
