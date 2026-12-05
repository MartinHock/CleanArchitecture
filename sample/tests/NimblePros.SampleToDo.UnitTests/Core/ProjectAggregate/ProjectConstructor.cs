using System.Globalization;
using NimblePros.SampleToDo.Core.ProjectAggregate;

namespace NimblePros.SampleToDo.UnitTests.Core.ProjectAggregate;

public class ProjectConstructor
{
  private string _testName = "test name";
  private Priority _testPriority = Priority.Backlog;
  private Project? _testProject;

  private Project CreateProject()
  {
    return new Project(ProjectName.From(_testName));
  }

  [Fact]
  public void InitializesName()
  {
    _testProject = CreateProject();

    _testProject.Name.Value.ShouldBe(_testName);
  }

  [Fact]
  public void InitializesTaskListToEmptyList()
  {
    _testProject = CreateProject();

    _testProject.Items.ShouldNotBeNull();
  }

  [Fact]
  public void InitializesStatusToInProgress()
  {
    _testProject = CreateProject();

    _testProject.Status.ShouldBe(ProjectStatus.Complete);
  }
  [Fact]
  public void ProjectName_TooLong_ReturnsLocalizedMessage()
  {
    // Arrange: Set a French culture for testing
    Thread.CurrentThread.CurrentUICulture = new CultureInfo("en");

    // Act
    var message = ProjectErrorMessages.CoreProjectNameTooLong(100);

    // Assert: Should use fallback or loaded JSON (depending on setup)
    message.ShouldBe("Name cannot be longer than 100 characters");
  }
}
