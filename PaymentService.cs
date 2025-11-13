REPO 5 – Payment-API-Connector
Name → Payment-API-Connector
Description → Stripe + Klarna C# connector with Polly (Perumas 2025)
→ Create repository
→ Add file → PaymentService.cs → paste:
```csharp
using Polly;
using System.Net.Http;
using System.Threading.Tasks;

public class PaymentService
{
    private readonly HttpClient _http = new HttpClient();

    public async Task<string> ChargeAsync(decimal amount)
    {
        var policy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(3, TimeSpan.FromMinutes(2));

        var response = await policy.ExecuteAsync(() =>
            _http.PostAsync("https://api.stripe.com/v1/charges", new StringContent($"amount={amount*100}")));

        return await response.Content.ReadAsStringAsync();
    }
}
