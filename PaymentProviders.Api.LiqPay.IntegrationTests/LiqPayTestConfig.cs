using System.Text.Json;

namespace PaymentProviders.Api.LiqPay.IntegrationTests;

/// <summary>
/// Keys of the LiqPay sandbox store the integration tests run against. Each value comes from an environment variable,
/// with a JSON key file as the fallback. The file is named by <c>LIQPAY_KEY_FILE</c> and holds the members named in
/// brackets:
/// <list type="bullet">
/// <item><c>LIQPAY_PUBLIC_KEY</c> [<c>publicKey</c>] - the public key of the store; a sandbox key starts with <c>sandbox_</c>.</item>
/// <item><c>LIQPAY_PRIVATE_KEY</c> [<c>privateKey</c>] - the private key of the store.</item>
/// </list>
/// </summary>
public static class LiqPayTestConfig
{
	public static string? PublicKey => Read("LIQPAY_PUBLIC_KEY", "publicKey");

	public static string? PrivateKey => Read("LIQPAY_PRIVATE_KEY", "privateKey");

	public static bool IsComplete => PublicKey != null && PrivateKey != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("LIQPAY_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
