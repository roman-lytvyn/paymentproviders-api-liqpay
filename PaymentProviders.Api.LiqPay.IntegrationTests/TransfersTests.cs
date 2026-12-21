namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class TransfersTests : TestsBase
{
	[Test]
	public async Task Payout_NeedsTheStoreToBeSetUpForIt()
	{
		RefusedWith(await Api.Transfers.PayOutAsync(new LiqPayPayoutRequest
		{
			OrderId = UniqueOrder("payout"),
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test",
			Ip = "203.0.113.10",
			ReceiverCard = GoodCard
		}), "err_b2c_settings");
	}

	[Test]
	public async Task Debit_NeedsATerminalForIt()
	{
		RefusedWith(await Api.Transfers.DebitCardAsync(new LiqPayCardDebitRequest
		{
			OrderId = UniqueOrder("debit"),
			Amount = 1.5m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test",
			Phone = Phone,
			Card = GoodCard,
			CardExpMonth = "12",
			CardExpYear = (DateTime.UtcNow.Year % 100 + 2).ToString(),
			CardCvv = "123"
		}), "err_terminal_notfound");
	}
}
