namespace PaymentProviders.Api.LiqPay.Transport;

/// <summary>Headers the client sets on a request for its own handlers; they are not sent to LiqPay.</summary>
internal static class LiqPayHeaders
{
	/// <summary>The operation of the request.</summary>
	public const string Action = "X-LiqPay-Action";
}
