using TUnit.Aspire;

namespace Users.IntegrationTests;

public class AppFixture : AspireFixture<Projects.AppHost>
{
    protected override void ConfigureBuilder(IDistributedApplicationTestingBuilder builder)
    {
        builder.Services.ConfigureHttpClientDefaults(clientBuilder =>
        {
            clientBuilder.AddStandardResilienceHandler();
        });
    }
}

[ClassDataSource<AppFixture>(Shared = SharedType.PerTestSession)]
public class IntegrationTest(AppFixture fixture)
{
    [Test]
    public async Task GetWebResourceRootReturnsOkStatusCode()
    {
        // Arrange
        var httpClient = fixture.CreateHttpClient("users-api");
        // Act
        var response = await httpClient.GetAsync("/health");
        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
    }
}