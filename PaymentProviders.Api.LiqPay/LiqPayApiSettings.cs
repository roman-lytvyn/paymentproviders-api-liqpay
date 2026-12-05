namespace PaymentProviders.Api.LiqPay;

/// <summary>Connection settings of a <see cref="LiqPayApiClient"/>.</summary>
public class LiqPayApiSettings
{
	/// <summary>Public key of the store. A test key starts with <c>sandbox_</c> and moves no money.</summary>
	public string PublicKey { get; set; } = null!;

	/// <summary>Private key of the store, which signs the requests.</summary>
	public string PrivateKey { get; set; } = null!;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
