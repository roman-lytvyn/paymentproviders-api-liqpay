using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace PaymentProviders.Api.LiqPay.Transport;

internal static class LiqPayJson
{
	public static readonly JsonSerializerSettings Settings = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		DateParseHandling = DateParseHandling.None,
		FloatParseHandling = FloatParseHandling.Decimal,
		ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() }
	};

	public static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings);

	/// <summary>The body as a JSON object, or <c>null</c> when it is something else.</summary>
	public static JObject? ReadObject(string? body)
	{
		try
		{
			return string.IsNullOrWhiteSpace(body) ? null : JsonConvert.DeserializeObject<JObject>(body!, Settings);
		}
		catch (JsonException)
		{
			return null;
		}
	}
}

/// <summary>Writes a date as <c>yyyy-MM-dd HH:mm:ss</c> in UTC.</summary>
internal sealed class UtcDateTimeConverter : JsonConverter
{
	public override bool CanRead => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(DateTimeOffset?);

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		writer.WriteValue(((DateTimeOffset)value!).UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

	public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer) =>
		throw new NotSupportedException();
}

/// <summary>Writes a date as a UNIX time, in seconds or milliseconds.</summary>
internal sealed class UnixTimeConverter : JsonConverter
{
	private readonly bool _milliseconds;

	public UnixTimeConverter() : this(false)
	{
	}

	public UnixTimeConverter(bool milliseconds) => _milliseconds = milliseconds;

	public override bool CanRead => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(DateTimeOffset?);

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
	{
		var date = (DateTimeOffset)value!;
		writer.WriteValue(_milliseconds ? date.ToUnixTimeMilliseconds() : date.ToUnixTimeSeconds());
	}

	public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
