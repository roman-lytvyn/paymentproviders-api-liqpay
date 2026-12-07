using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Parameters every request accepts.</summary>
public abstract class LiqPayRequest
{
	/// <summary>Language of the customer: <c>uk</c> or <c>en</c>.</summary>
	public string? Language { get; set; }

	/// <summary>Further parameters of the request, by their LiqPay names. They are sent as they are.</summary>
	[JsonExtensionData]
	public IDictionary<string, dynamic> AdditionalParameters { get; } = new Dictionary<string, dynamic>();
}

/// <summary>A request about one order of the store.</summary>
public class LiqPayOrderRequest : LiqPayRequest
{
	/// <summary>Your unique id of the purchase, up to 255 characters.</summary>
	public string OrderId { get; set; } = null!;
}

/// <summary>The sender of the money.</summary>
public abstract class LiqPaySenderRequest : LiqPayOrderRequest
{
	public string? SenderFirstName { get; set; }
	public string? SenderLastName { get; set; }
	public string? SenderEmail { get; set; }
	/// <summary>Numeric ISO 3166-1 code of the country.</summary>
	public string? SenderCountryCode { get; set; }
	public string? SenderState { get; set; }
	public string? SenderCity { get; set; }
	public string? SenderAddress { get; set; }
	public string? SenderPostalCode { get; set; }
	public string? SenderShippingState { get; set; }
}

/// <summary>A request that takes money for an order.</summary>
public abstract class LiqPayChargeRequest : LiqPaySenderRequest
{
	public decimal Amount { get; set; }

	/// <summary>See <see cref="LiqPayCurrencies"/>.</summary>
	public string Currency { get; set; } = null!;

	/// <summary>What the payment is for.</summary>
	public string Description { get; set; } = null!;

	/// <summary>Address LiqPay posts the status of the payment to, see <see cref="Webhooks.LiqPayCallbacks"/>.</summary>
	public string? ServerUrl { get; set; }

	/// <summary>Your id of the customer, up to 100 characters.</summary>
	public string? Customer { get; set; }

	/// <summary>Long record of the detail addenda.</summary>
	public dynamic? Dae { get; set; }

	public string? ProductCategory { get; set; }
	public string? ProductDescription { get; set; }
	public string? ProductName { get; set; }
	public string? ProductUrl { get; set; }

	/// <summary>Divides the money between up to five stores.</summary>
	public List<LiqPaySplitRule>? SplitRules { get; set; }

	/// <summary>Keeps <see cref="SplitRules"/> on the receipt only, without dividing the money.</summary>
	public bool? SplitTicketsOnly { get; set; }

	/// <summary>Data of the fiscal receipt.</summary>
	public LiqPayReceiptData? RroInfo { get; set; }
}

/// <summary>The share of one store in a split payment.</summary>
public class LiqPaySplitRule
{
	/// <summary>Public key of the store that receives the share.</summary>
	public string PublicKey { get; set; } = null!;
	public decimal Amount { get; set; }
	/// <summary>Who pays the commission: <c>sender</c> or <c>receiver</c>.</summary>
	public string? CommissionPayer { get; set; }
	public string? ServerUrl { get; set; }
	public LiqPayReceiptData? RroInfo { get; set; }
}

/// <summary>Data of the fiscal receipt.</summary>
public class LiqPayReceiptData
{
	public List<LiqPayReceiptItem>? Items { get; set; }

	/// <summary>Where to send the receipt.</summary>
	public List<string>? DeliveryEmails { get; set; }
}

/// <summary>A product on a fiscal receipt.</summary>
public class LiqPayReceiptItem
{
	/// <summary>Id of the product in the LiqPay cabinet.</summary>
	public long Id { get; set; }
	/// <summary>Quantity.</summary>
	public decimal Amount { get; set; }
	/// <summary>Price of one unit.</summary>
	public decimal Price { get; set; }
	/// <summary>Quantity times price.</summary>
	public decimal Cost { get; set; }
}

/// <summary>A request that may carry card data. Handling card data needs a PCI DSS certificate.</summary>
public abstract class LiqPayCardDataRequest : LiqPayChargeRequest
{
	/// <summary>Number of the card.</summary>
	public string? Card { get; set; }
	/// <summary>Two digits, such as <c>08</c>.</summary>
	public string? CardExpMonth { get; set; }
	/// <summary>Two digits, such as <c>30</c>.</summary>
	public string? CardExpYear { get; set; }
	public string? CardCvv { get; set; }
}
