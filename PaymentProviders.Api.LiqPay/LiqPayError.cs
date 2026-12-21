namespace PaymentProviders.Api.LiqPay;

/// <summary>Why a call did not succeed.</summary>
public class LiqPayError
{
	/// <summary>LiqPay's <c>err_code</c>, such as <c>invalid_signature</c> or <c>limit</c>.</summary>
	public string? Code { get; set; }

	/// <summary>What went wrong.</summary>
	public string? Message { get; set; }

	public override string ToString() => Code == null ? Message ?? "" : $"{Code} {Message}";
}
