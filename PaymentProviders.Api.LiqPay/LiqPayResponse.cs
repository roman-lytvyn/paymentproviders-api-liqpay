using System.Net;

namespace PaymentProviders.Api.LiqPay;

/// <summary>The outcome of one LiqPay call. API errors are returned here, not thrown.</summary>
public partial class LiqPayResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error LiqPay returned, when the call failed.</summary>
	public LiqPayError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
