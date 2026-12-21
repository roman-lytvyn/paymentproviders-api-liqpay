using PaymentProviders.Api.LiqPay.Models;

namespace PaymentProviders.Api.LiqPay.Transport;

internal static class LiqPayRequestExtensions
{
	/// <summary>Names the operation the request is sent for.</summary>
	public static T For<T>(this T request, string action) where T : LiqPayRequest
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request), "A request is required.");

		request.Operation = action;
		return request;
	}
}
