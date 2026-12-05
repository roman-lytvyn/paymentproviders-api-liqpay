using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.LiqPay.Transport;

namespace PaymentProviders.Api.LiqPay.UnitTests;

public class SignatureTests
{
	[TestCase("", "a7ffc6f8bf1ed76651c14756a061d662f580ff4de43b49fa82d80a4b80f8434a")]
	[TestCase("abc", "3a985da74fe225b2045c172d6bd390bd855f086e3e9d525b46bfe24511431532")]
	public void Sha3MatchesThePublishedValues(string text, string expected) =>
		Assert.That(Convert.ToHexString(Sha3.Hash256(Encoding.UTF8.GetBytes(text))).ToLowerInvariant(), Is.EqualTo(expected));

	[Test]
	public void Sha3MatchesThePlatformForEveryBlockBoundary()
	{
		if (!SHA3_256.IsSupported)
			Assert.Ignore("The platform has no SHA3-256.");

		var random = new Random(1);
		for (var length = 0; length <= 600; length++)
		{
			var data = new byte[length];
			random.NextBytes(data);
			Assert.That(Sha3.Hash256(data), Is.EqualTo(SHA3_256.HashData(data)), $"length {length}");
		}
	}

	[Test]
	public void ASignatureWrapsTheDataInThePrivateKey()
	{
		var expected = Convert.ToBase64String(Sha3.Hash256(Encoding.UTF8.GetBytes("keydatakey")));

		Assert.That(LiqPaySignature.Sign("key", "data"), Is.EqualTo(expected));
		Assert.That(LiqPaySignature.Matches(expected, expected), Is.True);
		Assert.That(LiqPaySignature.Matches(expected.Substring(1), expected), Is.False);
		Assert.That(LiqPaySignature.Matches(null, expected), Is.False);
	}
}
