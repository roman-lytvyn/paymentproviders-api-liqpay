namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class ReportsTests : TestsBase
{
	private static string Yesterday => DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");

	[Test]
	public async Task PaymentArchive_IsRead()
	{
		var now = DateTimeOffset.UtcNow;

		var archive = Ok(await Api.Reports.GetPaymentsAsync(new LiqPayArchiveRequest { DateFrom = now.AddDays(-1), DateTo = now }));

		Assert.That(archive.Data, Is.Not.Null);
	}

	[Test]
	public async Task PaymentArchive_HoldsAPaymentJustMade()
	{
		var orderId = UniqueOrder("archive");
		Ok(await Api.Payments.PayAsync(CardPayment(orderId)));
		var now = DateTimeOffset.UtcNow;

		var archive = Ok(await Api.Reports.GetPaymentsAsync(new LiqPayArchiveRequest { DateFrom = now.AddHours(-1), DateTo = now.AddMinutes(1) }));

		Assert.That(archive.Data!.Any(row => row.OrderId == orderId), Is.True);
	}

	[Test]
	public async Task Compensations_OfADayAreListed()
	{
		var list = Ok(await Api.Reports.GetCompensationsAsync(new LiqPayCompensationRequest { Date = Yesterday }));

		Assert.That(list.Data, Is.Not.Null);
	}

	[Test]
	public async Task Register_OfADayIsListed()
	{
		var list = Ok(await Api.Reports.GetRegisterAsync(new LiqPayRegisterRequest { Date = Yesterday }));

		Assert.That(list.Data, Is.Not.Null);
	}

	[Test]
	public async Task RegisterFile_IsRequested()
	{
		var file = Ok(await Api.Reports.RequestRegisterFileAsync(new LiqPayRegisterFileRequest { Date = Yesterday }));

		Assert.That(file.RegisterToken, Is.Not.Empty);
	}

	[Test]
	public async Task RegisterFileStatus_OfAnUnknownToken_IsRefused()
	{
		RefusedWith(await Api.Reports.GetRegisterFileStatusAsync(new LiqPayRegisterFileStatusRequest { RegisterToken = "unknown-token" }), "token_not_found");
	}
}
