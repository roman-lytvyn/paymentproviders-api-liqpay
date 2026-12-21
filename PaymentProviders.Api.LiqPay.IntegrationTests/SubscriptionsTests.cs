namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class SubscriptionsTests : TestsBase
{
	[Test]
	public async Task Subscription_IsCreatedUpdatedAndCancelled()
	{
		var orderId = UniqueOrder("sub");
		var card = CardPayment(orderId);

		var created = Ok(await Api.Subscriptions.CreateAsync(new LiqPaySubscriptionRequest
		{
			OrderId = orderId,
			Amount = card.Amount,
			Currency = card.Currency,
			Description = card.Description,
			Card = card.Card,
			CardExpMonth = card.CardExpMonth,
			CardExpYear = card.CardExpYear,
			CardCvv = card.CardCvv,
			Ip = card.Ip,
			SubscribePeriodicity = LiqPayPeriodicities.Month,
			SubscribeDateStart = DateTimeOffset.UtcNow
		}));
		Assert.That(created.Status, Is.EqualTo(LiqPayStatuses.Subscribed));

		Ok(await Api.Subscriptions.UpdateAsync(new LiqPaySubscriptionUpdateRequest
		{
			OrderId = orderId,
			Amount = 2m,
			Currency = LiqPayCurrencies.Uah,
			Description = "Integration test update"
		}));

		var cancelled = Ok(await Api.Subscriptions.CancelAsync(new LiqPayOrderRequest { OrderId = orderId }));
		Assert.That(cancelled.Status, Is.EqualTo(LiqPayStatuses.Unsubscribed));
	}
}
