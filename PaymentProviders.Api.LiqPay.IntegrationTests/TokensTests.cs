namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class TokensTests : TestsBase
{
	private static LiqPayTokenCreateRequest TokenRequest() => new()
	{
		Card = GoodCard,
		CardExpMonth = "12",
		CardExpYear = (DateTime.UtcNow.Year % 100 + 2).ToString(),
		CardCvv = "123",
		IsDebit = true,
		IsCredit = true
	};

	[Test]
	public async Task Token_IsNotIssuedInTheSandbox()
	{
		RefusedWith(await Api.Tokens.CreateAsync(TokenRequest()), "err_payment_auth");
	}

	[Test]
	public async Task UniqueToken_IsNotIssuedInTheSandbox()
	{
		var request = TokenRequest();
		request.ExpiredDate = DateTimeOffset.UtcNow.AddDays(30);

		RefusedWith(await Api.Tokens.CreateUniqueAsync(request), "err_payment_auth");
	}

	[Test]
	public async Task Token_WithoutAnExpiryDate_IsRefusedAsIncomplete()
	{
		var response = await Api.Tokens.CreateUniqueAsync(TokenRequest());

		RefusedWith(response, "err_missing");
	}

	[Test]
	public async Task Update_OfAnUnknownToken_ReportsItInTheAnswer()
	{
		var token = Ok(await Api.Tokens.UpdateAsync(new LiqPayTokenUpdateRequest { CardToken = "unknown-token", CardTokenAction = LiqPayTokenActions.Delete }));

		Assert.That(token.ErrCode, Is.EqualTo("err_card_token_not_found"));
	}
}
