namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>The payments of a period, or the transactions of a day or a compensation.</summary>
public class LiqPayTransactionList : LiqPayResult
{
	public List<LiqPayPayment>? Data { get; set; }
}
