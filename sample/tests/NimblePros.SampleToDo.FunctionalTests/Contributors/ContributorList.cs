using NimblePros.SampleToDo.Web;
using NimblePros.SampleToDo.Web.Contributors;

namespace NimblePros.SampleToDo.FunctionalTests.Contributors;

[Collection("Sequential")]
public class ContributorList : IClassFixture<CustomWebApplicationFactory<Program>>
{
  private readonly HttpClient _client;

  public ContributorList(CustomWebApplicationFactory<Program> factory)
  {
    _client = factory.CreateClient();
  }

  [Fact]
  public async Task ReturnsTwoContributors()
  {
    var result = await _client.GetAndDeserializeAsync<ContributorListResponse>("/Contributors");

    result.TotalCount.ShouldBe(25);
    result.Items.ShouldContain(i => i.Name == "Fake 1");
    result.Items.ShouldContain(i => i.Name == "Fake 2");
  }
}
