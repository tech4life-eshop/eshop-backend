using TUnit.Aspire;

namespace Users.IntegrationTests;

public class IntegrationTest
{
}
// public class AppFixture : AspireFixture<Projects.AppHost>
// {
//     protected override TimeSpan ResourceTimeout => TimeSpan.FromMinutes(3);
//
//     protected override IEnumerable<string> ResourcesToRemove() => ["api-gateway-mobile", "pgWeb", "pgadmin"];
//
//     protected override void ConfigureBuilder(IDistributedApplicationTestingBuilder builder)
//     {
//         builder.Services.ConfigureHttpClientDefaults(clientBuilder =>
//         {
//             clientBuilder.AddStandardResilienceHandler();
//         });
//     }
// }
//
// [ClassDataSource<AppFixture>(Shared = SharedType.PerTestSession)]
// public class IntegrationTest(AppFixture fixture)
// {
//     [Test]
//     public async Task GetWebResourceRootReturnsOkStatusCode()
//     {
//         // Arrange
//         var httpClient = fixture.CreateHttpClient("users-api");
//         // Act
//         var response = await httpClient.GetAsync("/health");
//         // Assert
//         await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
//     }
// }