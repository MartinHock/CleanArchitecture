using NimblePros.SampleToDo.Core.ProjectAggregate.Events;

namespace NimblePros.SampleToDo.UnitTests.Core.ProjectAggregate;

public class ToDoItemMarkComplete
{
  [Fact]
  public void SetsIsDoneToTrue()
  {
    var item = new ToDoItemBuilder()
        .WithDefaultValues()
        .Build();

    item.MarkComplete();

    item.IsDone.ShouldBeTrue();
  }

  [Fact]
  public void RaisesToDoItemCompletedEvent()
  {
    var item = new ToDoItemBuilder().Build();

    item.MarkComplete();

    item.DomainEvents.ShouldHaveSingleItem();
    item.DomainEvents.First().ShouldBeOfType<ToDoItemCompletedEvent>();
  }
}
