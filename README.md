# LiqPay API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fliqpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/liqpay/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fliqpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/liqpay/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fliqpay%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/liqpay/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.LiqPay)](https://www.nuget.org/packages/PaymentProviders.Api.LiqPay)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.LiqPay)](https://www.nuget.org/packages/PaymentProviders.Api.LiqPay)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/liqpay/-/blob/main/LICENSE)

A typed client for the [LiqPay API](https://www.liqpay.ua/en/doc/): the payment page, card, token and wallet payments,
holds, refunds, subscriptions, invoices, card tokens, payouts, reports, partner stores and callbacks.

- **One key pair.** Give it your public and private key; the client encodes and signs every request.
- **No exceptions for API errors.** Every call returns a response that holds either the result or LiqPay's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.LiqPay
```

## Quick start

1. Sign in to the [LiqPay business cabinet](https://www.liqpay.ua/en/adminbusiness) and open your company. The
   Settings > API tab shows the public key and the private key. A sandbox key pair is available in the same place; see the
   LiqPay documentation.
2. Build the form that sends the customer to LiqPay's payment page:

```csharp
using PaymentProviders.Api.LiqPay;
using PaymentProviders.Api.LiqPay.Models;

var liqpay = LiqPayApiClient.Create(publicKey, privateKey);

var form = liqpay.Checkout.CreateForm(new LiqPayCheckoutRequest
{
    OrderId = "order-1",
    Amount = 100,
    Currency = LiqPayCurrencies.Uah,
    Description = "Order 1",
    ResultUrl = "https://shop.example.com/thanks",
    ServerUrl = "https://shop.example.com/liqpay/callback"
});

var html = form.ToHtml();   // or post form.Data and form.Signature to form.Action yourself
```

Keys that start with `sandbox_` run in test mode and move no money. Test cards: `4242424242424242` succeeds,
`4000000000000002` fails with the error `limit`; use any future expiry date and any three digit CVV.

## Common tasks

Amounts are in units of the currency: `100.50m` is 100 hryvnias 50 kopiykas.

### Check a payment

```csharp
var payment = await liqpay.Payments.GetStatusAsync("order-1");

if (payment.IsSuccess && payment.Value!.Status == LiqPayStatuses.Success)
    Console.WriteLine(payment.Value.PaymentId);
```

### Hold money and take it later

Set `Action = LiqPayActions.Hold` on the checkout request, then complete the hold:

```csharp
await liqpay.Payments.CompleteHoldAsync(new LiqPayHoldCompletionRequest { OrderId = "order-1", Amount = 80 });
```

### Refund a payment

```csharp
var refund = await liqpay.Payments.RefundAsync("order-1", 20);
```

### Send an invoice

```csharp
var invoice = await liqpay.Invoices.SendAsync(new LiqPayInvoiceRequest
{
    OrderId = "order-2",
    Amount = 100,
    Currency = LiqPayCurrencies.Uah,
    Description = "Order 2",
    Email = "jane.doe@example.com"
});

Console.WriteLine(invoice.Value?.Href);
```

### Charge every month

On the payment page:

```csharp
var form = liqpay.Checkout.CreateForm(new LiqPayCheckoutRequest
{
    Action = LiqPayActions.Subscribe,
    OrderId = "membership-1",
    Amount = 100,
    Currency = LiqPayCurrencies.Uah,
    Description = "Membership",
    Subscribe = "1",
    SubscribeDateStart = DateTimeOffset.UtcNow,
    SubscribePeriodicity = LiqPayPeriodicities.Month
});
```

`Subscriptions.UpdateAsync` changes the amount and `Subscriptions.CancelAsync` stops the payments.

### Pay with a saved card

A token comes from the `CardToken` of a payment made with `RecurringByToken = "1"`, or from `Tokens.CreateAsync`:

```csharp
var charge = await liqpay.Payments.PayByTokenAsync(new LiqPayTokenPaymentRequest
{
    OrderId = "order-3",
    CardToken = cardToken,
    Amount = 100,
    Currency = LiqPayCurrencies.Uah,
    Description = "Order 3",
    Ip = customerIp
});
```

### Pay with card data on your server

Handling card data needs a PCI DSS certificate. When the status asks for a further check, confirm the payment:

```csharp
var paid = await liqpay.Payments.PayAsync(new LiqPayCardPaymentRequest
{
    OrderId = "order-4",
    Amount = 100,
    Currency = LiqPayCurrencies.Uah,
    Description = "Order 4",
    Card = cardNumber,
    CardExpMonth = "03",
    CardExpYear = "30",
    CardCvv = cvv,
    Phone = "380950000001",
    Ip = customerIp
});

if (paid.Value?.Status == LiqPayStatuses.OtpVerify)
    await liqpay.Payments.ConfirmWithOtpAsync(paid.Value.ConfirmToken!, password);
```

### Parameters and actions without their own member

Every request takes further parameters by their LiqPay names, and `Requests` sends any action:

```csharp
var request = new LiqPayCheckoutRequest
{
    OrderId = "order-5",
    Amount = 100,
    Currency = LiqPayCurrencies.Uah,
    Description = "Order 5",
    AdditionalParameters = { ["parameter_name"] = "value" }
};

var answer = await liqpay.Requests.SendAsync("status", new { OrderId = "order-1" });
```

PrivatBank's public exchange rate API and the data exchange with point of sale systems are separate services and are
not covered.

## Handling responses

Calls return `LiqPayResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when LiqPay did what was asked |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer; a refused operation keeps it too, with the details of the payment |
| `Error` | `Code` (`err_code`) and `Message` (`err_description`), `null` when the call succeeded |

LiqPay answers with HTTP `200` for refused requests too, so check `IsSuccess`. A payment can succeed as a call and still
wait for money or for the customer: follow its `Status`, or the callbacks. `GetStatusAsync` succeeds for every payment it
finds, a failed one included.

```csharp
var response = await liqpay.Payments.RefundAsync("order-1", 20);

if (!response.IsSuccess)
    Console.WriteLine($"{response.Error!.Code}: {response.Error.Message}");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var payment = await liqpay.Payments.GetStatusAsync("order-1", timeout.Token);
```

The request timeout is a setting. The third argument of the constructor takes your own `HttpMessageHandler`, for
example for a proxy:

```csharp
var liqpay = new LiqPayApiClient(new LiqPayApiSettings
{
    PublicKey = publicKey,
    PrivateKey = privateKey,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

LiqPay posts the result of a payment to its `ServerUrl` as a form with the fields `data` and `signature`. Check the
signature before trusting the data:

```csharp
using PaymentProviders.Api.LiqPay.Webhooks;

var callbacks = new LiqPayCallbacks(publicKey, privateKey);

app.MapPost("/liqpay/callback", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    string? data = form["data"];

    if (!callbacks.Verify(data, form["signature"]))
        return Results.Unauthorized();

    var payment = LiqPayCallbacks.Parse(data!);
    if (payment.Status == LiqPayStatuses.Success)
    {
        // compare the amount and currency with your order, then deliver
    }

    return Results.Ok();
});
```

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var liqpay = new LiqPayApiClient(new LiqPayApiSettings { PublicKey = publicKey, PrivateKey = privateKey }, new ConsoleApiLogger());
```

> **Careful:** the `data` field of a request is only encoded, so it shows card data and personal data to anyone who
> reads it. Do not write bodies to logs as they are.

## Running the tests

The unit tests need no LiqPay account:

```
dotnet test PaymentProviders.Api.LiqPay.UnitTests
```

The integration tests call LiqPay with the keys of a sandbox store (the public key starts with `sandbox_`). Provide them
through the `LIQPAY_PUBLIC_KEY` and `LIQPAY_PRIVATE_KEY` environment variables (or a JSON file with `publicKey` and
`privateKey` members, named by `LIQPAY_KEY_FILE`) and run:

```
dotnet test PaymentProviders.Api.LiqPay.IntegrationTests
```

Without keys these tests are skipped. The callback tests additionally need `WEBHOOK_INBOX_URL` and `WEBHOOK_INBOX_TOKEN`:
each test pays with the inbox as `server_url`, waits for the real callback and checks its signature.

A run also writes `endpoints.txt` next to the test assembly: every operation of the client, marked as successful, as
refused by LiqPay with the reason listed in `SandboxLimits.cs`, or as pending. The pipeline fails on an operation with
neither a successful call nor a reason.

## License

[MIT](https://git.lytvyn.org/payments/api/liqpay/-/blob/main/LICENSE)
