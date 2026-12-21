namespace PaymentProviders.Api.LiqPay;

/// <summary>What <c>token_update</c> does with a token.</summary>
public static class LiqPayTokenActions
{
	public const string Suspend = "SUSPEND";
	public const string Unsuspend = "UNSUSPEND";
	public const string Delete = "DELETE";
}
