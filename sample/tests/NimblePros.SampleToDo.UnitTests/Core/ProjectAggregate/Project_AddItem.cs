using NimblePros.SampleToDo.Core.ProjectAggregate;

namespace NimblePros.SampleToDo.UnitTests.Core.ProjectAggregate;

public class Project_AddItem
{
  private Project _testProject = new Project(ProjectName.From("some name"));

  [Fact]
  public void AddsItemToItems()
  {
    var _testItem = new ToDoItem(title: ToDoItemTitle.From("title"),
      description: ToDoItemDescription.From("description"));

    _testProject.AddItem(_testItem);

    _testProject.Items.ShouldContain(_testItem);
  }

  [Fact]
  public void ThrowsExceptionGivenNullItem()
  {
#nullable disable
    Action action = () => _testProject.AddItem(null);
#nullable enable

    var ex = Should.Throw<ArgumentNullException>(action);
    ex.ShouldBeOfType<ArgumentNullException>();
    ex.ParamName.ShouldBe("newItem");
  }
}
