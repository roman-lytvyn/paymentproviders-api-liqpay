namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Looks up a store by the phone number of its owner.</summary>
public class LiqPayStoreByPhoneRequest : LiqPayRequest
{
	public string Phone { get; set; } = null!;
}
