using System.Text;

namespace PaymentProviders.Api.LiqPay.Transport;

internal static class LiqPaySignature
{
	/// <summary><c>base64(sha3-256(private_key + data + private_key))</c>.</summary>
	public static string Sign(string privateKey, string data) =>
		Convert.ToBase64String(Sha3.Hash256(Encoding.UTF8.GetBytes(privateKey + data + privateKey)));

	/// <summary>Compares two signatures in a time that does not depend on where they differ.</summary>
	public static bool Matches(string? received, string expected)
	{
		if (received == null || received.Length != expected.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < expected.Length; i++)
			difference |= received[i] ^ expected[i];
		return difference == 0;
	}
}
