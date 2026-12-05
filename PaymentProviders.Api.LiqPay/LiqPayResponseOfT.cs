namespace PaymentProviders.Api.LiqPay;

/// <summary>The outcome of a LiqPay call that answers with a body.</summary>
public class LiqPayResponse<T> : LiqPayResponse
{
	/// <summary>
	/// The parsed answer. A refused operation keeps it next to <see cref="LiqPayResponse.Error"/>, with the details
	/// LiqPay returned; empty when the answer cannot be read.
	/// </summary>
	public T? Value { get; set; }
}
