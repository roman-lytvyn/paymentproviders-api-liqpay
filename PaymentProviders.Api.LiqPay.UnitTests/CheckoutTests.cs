using System.Text;
using PaymentProviders.Api.LiqPay.Models;
using PaymentProviders.Api.LiqPay.Transport;
using PaymentProviders.Api.LiqPay.Webhooks;

namespace PaymentProviders.Api.LiqPay.UnitTests;

public class CheckoutTests : ClientTestBase
{
	private static string Encode(string json) => Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

	[Test]
	public void AFormIsSignedAndNothingIsSent()
	{
		var (client, handler) = Create();

		var form = client.Checkout.CreateForm(new LiqPayCheckoutRequest
		{
			Action = LiqPayActions.Hold, OrderId = "order-1", Amount = 5m, Currency = "UAH", Description = "Mug"
		});

		Assert.That(handler.Requests, Is.Empty);
		Assert.That(form.Action, Is.EqualTo("https://www.liqpay.ua/api/3/checkout"));
		Assert.That(form.Signature, Is.EqualTo(LiqPaySignature.Sign(PrivateKey, form.Data)));
		var sent = Decode(form.Data);
		Assert.That((string?)sent["action"], Is.EqualTo("hold"));
		Assert.That((int)sent["version"]!, Is.EqualTo(7));
		var html = form.ToHtml("Pay <now>");
		Assert.That(html, Does.Contain($"value=\"{form.Data}\"").And.Contain($"value=\"{form.Signature}\""));
		Assert.That(html, Does.Contain("Pay &lt;now&gt;").And.Not.Contain(PrivateKey));
	}

	[Test]
	public void ASignedCallbackIsAcceptedAndRead()
	{
		var data = Encode($"{{\"public_key\":\"{PublicKey}\",\"order_id\":\"order-1\",\"status\":\"success\",\"amount\":5.5}}");
		var callbacks = new LiqPayCallbacks(PublicKey, PrivateKey);

		Assert.That(callbacks.Verify(data, LiqPaySignature.Sign(PrivateKey, data)), Is.True);
		var payment = LiqPayCallbacks.Parse(data);
		Assert.That(payment.OrderId, Is.EqualTo("order-1"));
		Assert.That(payment.Amount, Is.EqualTo(5.5m));
	}

	[Test]
	public void OtherCallbacksAreRejected()
	{
		var callbacks = new LiqPayCallbacks(PublicKey, PrivateKey);
		var other = Encode("{\"public_key\":\"i999\",\"status\":\"success\"}");
		var text = Encode("text");

		Assert.That(callbacks.Verify(other, LiqPaySignature.Sign(PrivateKey, other)), Is.False);
		Assert.That(callbacks.Verify(text, LiqPaySignature.Sign(PrivateKey, text)), Is.False);
		Assert.That(callbacks.Verify(other, LiqPaySignature.Sign("another key", other)), Is.False);
		Assert.That(callbacks.Verify("!!", LiqPaySignature.Sign(PrivateKey, "!!")), Is.False);
		Assert.That(callbacks.Verify(null, null), Is.False);
		Assert.Throws<ArgumentException>(() => LiqPayCallbacks.Parse("!!"));
		Assert.Throws<ArgumentException>(() => LiqPayCallbacks.Parse(text));
		Assert.Throws<ArgumentException>(() => _ = new LiqPayCallbacks("", PrivateKey));
		Assert.Throws<ArgumentException>(() => _ = new LiqPayCallbacks(PublicKey, ""));
	}
}
