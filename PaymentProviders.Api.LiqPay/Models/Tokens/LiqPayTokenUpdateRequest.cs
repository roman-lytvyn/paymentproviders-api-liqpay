namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Suspends, resumes or deletes a card token.</summary>
public class LiqPayTokenUpdateRequest : LiqPayRequest
{
	public string CardToken { get; set; } = null!;

	/// <summary>See <see cref="LiqPayTokenActions"/>.</summary>
	public string CardTokenAction { get; set; } = null!;
}
