namespace SimpleApi.IntegrationTests.TestInfrastructure;

[CollectionDefinition("SharedTestCollection")]
public class SharedTestCollectionDefinition : ICollectionFixture<CustomWebApplicationFactory>
{
}
