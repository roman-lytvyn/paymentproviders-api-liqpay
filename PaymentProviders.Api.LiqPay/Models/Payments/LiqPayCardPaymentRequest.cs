using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>A payment or hold made from your server with a card or a wallet token.</summary>
public class LiqPayCardPaymentRequest : LiqPayCardDataRequest
{
	/// <summary>IP address of the customer.</summary>
	public string? Ip { get; set; }

	/// <summary>Phone of the payer, which receives the one time password.</summary>
	public string? Phone { get; set; }

	/// <summary>Kind of wallet token, see <see cref="LiqPayWalletTypes"/>.</summary>
	[JsonProperty("paytype")]
	public string? PayType { get; set; }

	public string? ApayToken { get; set; }
	public string? GpayToken { get; set; }

	/// <summary>Cryptogram of a decrypted token.</summary>
	public string? Tavv { get; set; }

	/// <summary>Id of the original transaction, for recurring Visa token payments.</summary>
	public string? Tid { get; set; }

	/// <summary>Electronic commerce indicator.</summary>
	public string? Eci { get; set; }

	/// <summary>3-D Secure cryptogram.</summary>
	public string? Cavv { get; set; }

	/// <summary>3-D Secure version.</summary>
	public string? Tdsv { get; set; }

	[JsonProperty("dsTransID")]
	public string? DsTransId { get; set; }

	/// <summary>The <c>cres</c> of a passed 3-D Secure 2.0 check.</summary>
	public string? Cres { get; set; }

	/// <summary>The <c>PaRes</c> of a passed 3-D Secure 1.0 check.</summary>
	public string? MpiPares { get; set; }

	/// <summary>The <c>MD</c> of a passed 3-D Secure 1.0 check.</summary>
	public string? MpiMd { get; set; }

	/// <summary><c>1</c> checks the payment without taking money; <c>tariffs</c> answers with the fees.</summary>
	public string? Prepare { get; set; }

	/// <summary><c>1</c> asks for a card token in the callback.</summary>
	[JsonProperty("recurringbytoken")]
	public string? RecurringByToken { get; set; }

	/// <summary>The payment runs without the customer.</summary>
	public bool? IsRecurring { get; set; }

	public string? ResultUrl { get; set; }
}
