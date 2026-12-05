using System.Net;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A form that takes the customer's browser to LiqPay's payment page.</summary>
public class LiqPayCheckoutForm
{
	internal LiqPayCheckoutForm(string action, string data, string signature)
	{
		Action = action;
		Data = data;
		Signature = signature;
	}

	/// <summary>Address the form is posted to.</summary>
	public string Action { get; }

	/// <summary>Value of the <c>data</c> field.</summary>
	public string Data { get; }

	/// <summary>Value of the <c>signature</c> field.</summary>
	public string Signature { get; }

	/// <summary>The form as HTML with a submit button.</summary>
	public string ToHtml(string buttonText = "Pay") =>
		$"<form method=\"POST\" action=\"{Action}\" accept-charset=\"utf-8\">" +
		$"<input type=\"hidden\" name=\"data\" value=\"{Data}\"/>" +
		$"<input type=\"hidden\" name=\"signature\" value=\"{Signature}\"/>" +
		$"<button type=\"submit\">{WebUtility.HtmlEncode(buttonText)}</button></form>";
}
