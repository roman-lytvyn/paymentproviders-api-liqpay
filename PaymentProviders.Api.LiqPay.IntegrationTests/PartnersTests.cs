namespace PaymentProviders.Api.LiqPay.IntegrationTests;

public class PartnersTests : TestsBase
{
	[Test]
	public async Task MccCodes_AreListed()
	{
		var codes = Ok(await Api.Partners.ListMccCodesAsync());

		Assert.That(codes.MccCodes, Is.Not.Empty);
		Assert.That(codes.MccCodes!.Any(code => !string.IsNullOrEmpty(code.Name)), Is.True);
		Assert.That(codes.MccCodes!.Any(code => code.MccCode != null && code.ParentId != null), Is.True);
	}

	[Test]
	public async Task MccCodes_AreListedInEnglish()
	{
		Ok(await Api.Partners.ListMccCodesAsync("en"));
	}

	[Test]
	public async Task Documents_OfACodeAreListed()
	{
		var documents = Ok(await Api.Partners.ListMccDocumentsAsync("5411"));

		Assert.That(documents.ExpectedDocs, Is.Not.Empty);
		Assert.That(documents.ExpectedDocs![0].DocId, Is.Not.Null);
		Assert.That(documents.ExpectedDocs[0].Name, Is.Not.Empty);
	}

	[Test]
	public async Task StoreOperations_NeedAPartnerAccount()
	{
		RefusedWith(await Api.Partners.GetStoreAsync("sandbox_unknown"), "err_access");
		RefusedWith(await Api.Partners.FindStoreByPhoneAsync(Phone), "err_access");
		RefusedWith(await Api.Partners.CreateStoreAsync(new LiqPayShopRequest { Name = "Integration test" }), "err_access");
		RefusedWith(await Api.Partners.UpdateStoreAsync(new LiqPayShopRequest { MerchantPublicKey = "sandbox_unknown" }), "err_access");
		RefusedWith(await Api.Partners.RegisterStoreAsync(new LiqPayShopRequest { Name = "Integration test" }), "err_access");
	}
}
