using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.LiqPay.UnitTests;

public abstract class ClientTestBase
{
	protected const string PublicKey = "sandbox_test_public";
	protected const string PrivateKey = "sandbox_test_private";

	protected static (LiqPayApiClient Client, StubHandler Handler) Create(string json = "{\"result\":\"ok\",\"status\":\"success\"}",
		HttpStatusCode status = HttpStatusCode.OK)
	{
		var handler = new StubHandler(_ => StubHandler.Json(status, json));
		var settings = new LiqPayApiSettings { PublicKey = PublicKey, PrivateKey = PrivateKey };
		return (new LiqPayApiClient(settings, innerHandler: handler), handler);
	}

	/// <summary>The fields of a posted form.</summary>
	protected static Dictionary<string, string> Form(StubHandler handler) =>
		handler.Bodies.Single().Split('&')
			.Select(pair => pair.Split('='))
			.ToDictionary(pair => pair[0], pair => Uri.UnescapeDataString(pair[1].Replace('+', ' ')));

	/// <summary>The request carried by the <c>data</c> field.</summary>
	protected static JObject Sent(StubHandler handler) => Decode(Form(handler)["data"]);

	protected static JObject Decode(string data) =>
		JsonConvert.DeserializeObject<JObject>(Encoding.UTF8.GetString(Convert.FromBase64String(data)),
			new JsonSerializerSettings { DateParseHandling = DateParseHandling.None, FloatParseHandling = FloatParseHandling.Decimal })!;
}
