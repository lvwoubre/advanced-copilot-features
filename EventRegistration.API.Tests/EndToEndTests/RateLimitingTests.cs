using System.Net;
using EventRegistration.API.Tests.Infrastructure;

namespace EventRegistration.API.Tests.EndToEndTests;

public class RateLimitingTests
{
    [Fact]
    public async Task GlobalLimit_IsSharedAcrossClientsAndEndpoints()
    {
        await using var factory = new EventRegistrationApiFactory();
        using var firstClient = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using var secondClient = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        for (var i = 0; i < 100; i++)
        {
            var client = i % 2 == 0 ? firstClient : secondClient;
            var path = i % 2 == 0 ? "/api/events" : "/api/events/-1";
            using var response = await client.GetAsync(path);
            Assert.Equal(i % 2 == 0 ? HttpStatusCode.OK : HttpStatusCode.NotFound, response.StatusCode);
        }

        using var rejected = await secondClient.GetAsync("/api/events");
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
    }
}
