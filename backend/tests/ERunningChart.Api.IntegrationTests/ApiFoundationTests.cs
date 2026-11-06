using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ERunningChart.Api.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ERunningChart.Api.IntegrationTests;

public sealed class ApiFoundationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Health_RespondsWithoutDatabaseConfiguration()
    {
        using var client = CreateClient(factory);

        var response = await client.GetFromJsonAsync<HealthResponse>("/api/v1/health");

        Assert.NotNull(response);
        Assert.Equal("Healthy", response.Status);
        Assert.Equal("ERunningChart.Api", response.Service);
    }

    [Fact]
    public async Task Development_OpenApiDescribesTheHealthEndpoint()
    {
        using var client = CreateClient(factory);
        using var response = await client.GetAsync("/openapi/v1.json");

        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(document.RootElement.GetProperty("paths").TryGetProperty("/api/v1/health", out _));
    }

    [Fact]
    public async Task Production_DoesNotExposeOpenApi()
    {
        using var productionFactory = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var client = CreateClient(productionFactory);

        using var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UnknownRoute_ReturnsProblemDetailsWithTraceId()
    {
        using var client = CreateClient(factory);
        using var response = await client.GetAsync("/api/v1/unknown");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(404, problem.Status);
        Assert.True(problem.Extensions.ContainsKey("traceId"));
    }

    [Theory]
    [InlineData("http://localhost:5173", true)]
    [InlineData("https://untrusted.example", false)]
    public async Task Development_PreflightHonorsConfiguredOrigins(string origin, bool allowed)
    {
        using var client = CreateClient(factory);

        using var response = await SendPreflight(client, origin);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
        if (allowed)
        {
            Assert.Equal(origin, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
        }
    }

    [Fact]
    public async Task Production_DoesNotAllowDevelopmentFrontendOriginsByDefault()
    {
        using var productionFactory = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var client = CreateClient(productionFactory);

        using var response = await SendPreflight(client, "http://localhost:5173");

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    private static HttpClient CreateClient(WebApplicationFactory<Program> application)
    {
        return application.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
    }

    private static async Task<HttpResponseMessage> SendPreflight(HttpClient client, string origin)
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/health");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        return await client.SendAsync(request);
    }
}
