namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class InvoicesTests : TestsBase
{
	[Test]
	public async Task Invoice_IsSentAndCancelled()
	{
		var orderId = UniqueOrder("invoice");

		Ok(await Api.Invoices.SendAsync(new LiqPayInvoiceRequest
		{
			OrderId = orderId,
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test",
			Email = "jane.doe@example.com"
		}));

		Ok(await Api.Invoices.CancelAsync(new LiqPayOrderRequest { OrderId = orderId }));
	}

	[Test]
	public async Task Units_AreListed()
	{
		Ok(await Api.Invoices.ListUnitsAsync());
		Ok(await Api.Invoices.ListUnitsByLanguageAsync(new LiqPayUnitsRequest { Language = "en", HideLanguageInNames = true }));
	}
}
