namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class ReportsTests : TestsBase
{
	[Test]
	public async Task PaymentArchive_IsRead()
	{
		var now = DateTimeOffset.UtcNow;

		Ok(await Api.Reports.GetPaymentsAsync(new LiqPayArchiveRequest { DateFrom = now.AddDays(-1), DateTo = now }));
	}
}
