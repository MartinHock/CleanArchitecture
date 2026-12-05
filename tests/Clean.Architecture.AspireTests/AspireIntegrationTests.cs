namespace Clean.Architecture.AspireTests.Tests;

public class AspireIntegrationTests
{
    [Fact]
    public async Task AppHostDefinesExpectedResources()
    {
        await using var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Clean_Architecture_AspireHost>(TestContext.Current.CancellationToken);

        builder.Resources.ShouldContain(resource => resource.Name == "sqlserver");
        builder.Resources.ShouldContain(resource => resource.Name == "papercut");
        builder.Resources.ShouldContain(resource => resource.Name == "web");
        builder.Resources.ShouldContain(resource => resource.Name == "cleanarchitecture");
    }

    [Fact]
    public async Task WebWaitsForDatabaseAndMailServer()
    {
        await using var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Clean_Architecture_AspireHost>(TestContext.Current.CancellationToken);

        var web = builder.Resources.Single(resource => resource.Name == "web");
        var waits = web.Annotations.OfType<WaitAnnotation>();

        waits.ShouldContain(wait => wait.Resource.Name == "cleanarchitecture");
        waits.ShouldContain(wait => wait.Resource.Name == "papercut");
    }

    [Fact]
    public async Task WebReferencesApplicationDatabase()
    {
        await using var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Clean_Architecture_AspireHost>(TestContext.Current.CancellationToken);

        var web = builder.Resources.Single(resource => resource.Name == "web");
        web.Annotations.OfType<ResourceRelationshipAnnotation>()
            .ShouldContain(relationship => relationship.Resource.Name == "cleanarchitecture"
                && relationship.Type == "Reference");
    }
}
