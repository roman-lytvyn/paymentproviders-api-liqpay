namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Confirms a payment that waits for the customer. Set the value the status of the payment asks for.</summary>
public class LiqPayConfirmRequest : LiqPayRequest
{
	/// <summary>The <c>confirm_token</c> of the payment.</summary>
	public string ConfirmToken { get; set; } = null!;

	/// <summary>Phone number of the customer, for the status <c>phone_verify</c>.</summary>
	public string? Phone { get; set; }

	/// <summary>One time password, for the status <c>otp_verify</c>.</summary>
	public string? Otp { get; set; }

	/// <summary>CVV of the card, for the status <c>cvv_verify</c>.</summary>
	public string? CardCvv { get; set; }
}
