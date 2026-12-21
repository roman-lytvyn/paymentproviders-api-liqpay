namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The result of the card check of 3-D Secure.</summary>
public class LiqPayMpiResult : LiqPayPayment
{
	public string? MpiVersion { get; set; }
	/// <summary><c>Y</c> or <c>A</c>: no further check; <c>C</c>: show <see cref="MpiForm"/>; <c>N</c>: refused.</summary>
	public string? MpiStatus { get; set; }
	public string? MpiForm { get; set; }
	public string? MpiReqUrl { get; set; }
	public string? MpiReqPareq { get; set; }
	public string? MpiReqMd { get; set; }
}
