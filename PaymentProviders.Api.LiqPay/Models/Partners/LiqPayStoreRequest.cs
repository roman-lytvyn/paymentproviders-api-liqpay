namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Looks up a store by its public key.</summary>
public class LiqPayStoreRequest : LiqPayRequest
{
	public string MerchantPublicKey { get; set; } = null!;
}
