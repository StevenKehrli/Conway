using System.Net;
using System.Net.Mime;
using Conway.Services;

namespace Conway.IntegrationTests.Features.v1.Boards;

public class RateLimiterTests(IntegrationTestFixture fixture) : IClassFixture<IntegrationTestFixture>
{
    [Fact]
    public async Task GetBoardFinal_ConcurrencyLimitExceeded_Returns503()
    {
        // Same non-converging board used in GetBoardFinalTests — 1024×1024 random
        // board at ~50% density that does not stabilize within MaxSteps (10,000 steps).
        const int width = 1024;
        const int height = 1024;
        const int seed = 2;

        var rng = new Random(seed);
        var liveCells = Enumerable
            .Range(0, width * height)
            .Where(_ => rng.NextDouble() < 0.5)
            .Select(i => new Cell { X = i % width, Y = i / width })
            .ToArray();

        var board = await fixture.SaveBoardAsync(width, height, liveCells);
        var client = fixture.CreateClient();

        // The rate limiter is middleware — it runs before the handler, so all requests
        // hit the concurrency checkpoint simultaneously before any simulation begins.
        // ProcessorCount * 4 ensures more than half overflow the permit + queue capacity
        // and get immediate 503s. The CTS cancels all in-flight requests as soon as the
        // first 503 arrives so permitted simulations don't run to completion.
        using var cts = new CancellationTokenSource();
        var requestCount = Environment.ProcessorCount * 4;
        var tasks = Enumerable
            .Range(0, requestCount)
            .Select(async _ =>
            {
                try
                {
                    var response = await client.GetAsync($"/v1/boards/{board.Id}/final", cts.Token);
                    if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
                    {
                        cts.Cancel();
                    }
                    return response;
                }
                catch (OperationCanceledException)
                {
                    return null;
                }
            })
            .ToList(); // materialise all tasks before awaiting so requests are fired concurrently

        var responses = await Task.WhenAll(tasks);

        var rejected = responses.First(r => r?.StatusCode == HttpStatusCode.ServiceUnavailable);
        Assert.NotNull(rejected);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, rejected.Content.Headers.ContentType?.MediaType);
    }
}
