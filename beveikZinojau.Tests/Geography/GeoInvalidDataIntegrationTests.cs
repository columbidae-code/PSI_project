using System.Net;
using System.Net.Http.Json;
using beveikZinojau.lt.Data;
using beveikZinojau.lt.Services.Geography.GeoGameRecords;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace beveikZinojau.Tests.Geography;

public class GeoInvalidDataIntegrationTests
{
    [Fact]
    public async Task GetQuestion_NoCountriesInRealStore_ReturnsNotFound()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    var testConnectionString =
                        Environment.GetEnvironmentVariable("TEST_DB_CONNECTION");

                    if (!string.IsNullOrWhiteSpace(testConnectionString))
                    {
                        config.AddInMemoryCollection(new Dictionary<string, string?>
                        {
                            ["ConnectionStrings:DefaultConnection"] = testConnectionString
                        });
                    }
                });
            });

        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        // Ensure real database table is empty for this test scenario
        await db.Database.ExecuteSqlRawAsync("DELETE FROM \"Countries\";");

        var sessionResponse = await client.PostAsJsonAsync(
            "/api/geoquestions/session",
            new
            {
                questionCount = 2,
                questionTypes = new[] { "capital" }
            });

        sessionResponse.EnsureSuccessStatusCode();

        var session = await sessionResponse.Content
            .ReadFromJsonAsync<GeoSessionCreated>();

        Assert.NotNull(session);

        var response = await client.PostAsJsonAsync(
            $"/api/geoquestions/session/{session.SessionId}/questions",
            new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}