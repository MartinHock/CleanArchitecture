using NimblePros.SampleToDo.Core.Interfaces;
using NimblePros.SampleToDo.Core.ProjectAggregate;
using NimblePros.SampleToDo.Core.Services;

namespace NimblePros.SampleToDo.UnitTests.Core.Services;

public class ToDoItemSearchServiceTests
{
  private readonly IToDoItemSearchService _service;
  private readonly IRepository<Project> _repo = Substitute.For<IRepository<Project>>();

  public ToDoItemSearchServiceTests()
  {
    _service = new ToDoItemSearchService(_repo);

  }

  [Fact]
  public async Task ReturnsValidationErrors()
  {
    var projects = await _service.GetAllIncompleteItemsAsync(ProjectId.From(0), string.Empty);

    projects.ValidationErrors.ShouldNotBeEmpty();
  }

  [Fact]
  public async Task ReturnsProjectNotFound()
  {
    var projects = await _service.GetAllIncompleteItemsAsync(ProjectId.From(100), "Hello");

    projects.Status.ShouldBe(ResultStatus.NotFound);
  }

  [Fact]
  public async Task ReturnsAllIncompleteItems()
  {
    var title = "Some Title";
    Project project = new Project(ProjectName.From("Cool Project"));

    project.AddItem(new ToDoItem(title: ToDoItemTitle.From(title), description: ToDoItemDescription.From("Some Description")));

    _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<Project>>(), Arg.Any<CancellationToken>())
      .Returns(project);

    var projects = await _service.GetAllIncompleteItemsAsync(ProjectId.From(1), title);

    projects.ValidationErrors.ShouldBeEmpty();
    projects.Value.First().Title.Value.ShouldBe(title);
    projects.Value.Count.ShouldBe(project.Items.Count());
  }

  [Fact]
  public async Task ReturnsInvalidGivenNullSearchString()
  {
    var result = await _service.GetAllIncompleteItemsAsync(ProjectId.From(1), null!);
    result.Status.ShouldBe(ResultStatus.Invalid);
    result.ValidationErrors.Single().ErrorMessage.ShouldBe("searchString is required.");
  }

  [Fact]
  public async Task ReturnsNotFoundGivenNoRemainingItems()
  {
    var project = new Project(ProjectName.From("Project"));
    project.AddItem(new ToDoItem().MarkComplete());
    _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<Project>>(), Arg.Any<CancellationToken>())
      .Returns(project);

    var result = await _service.GetNextIncompleteItemAsync(ProjectId.From(1));

    result.Status.ShouldBe(ResultStatus.NotFound);
  }

  [Fact]
  public async Task ReturnsFirstIncompleteItem()
  {
    var project = new Project(ProjectName.From("Project"));
    var first = new ToDoItem();
    project.AddItem(new ToDoItem().MarkComplete());
    project.AddItem(first);
    project.AddItem(new ToDoItem());
    _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<Project>>(), Arg.Any<CancellationToken>())
      .Returns(project);

    var result = await _service.GetNextIncompleteItemAsync(ProjectId.From(1));

    result.Status.ShouldBe(ResultStatus.Ok);
    result.Value.ShouldBeSameAs(first);
  }
}
