using NimblePros.SampleToDo.Core.ProjectAggregate;

namespace NimblePros.SampleToDo.IntegrationTests.Data;

public class EfRepositoryUpdate : BaseEfRepoTestFixture
{
  [Fact]
  public async Task UpdatesItemAfterAddingIt()
  {
    var cancellationToken = TestContext.Current.CancellationToken;
    // add a project
    var repository = GetRepository();
    var initialName = Guid.NewGuid().ToString();
    var project = new Project(ProjectName.From(initialName));

    await repository.AddAsync(project, cancellationToken);

    // detach the item so we get a different instance
    _dbContext.Entry(project).State = EntityState.Detached;

    // fetch the item and update its title
    var newProject = (await repository.ListAsync(cancellationToken))
        .FirstOrDefault(project => project.Name == initialName);
    if (newProject == null)
    {
      newProject.ShouldNotBeNull();
      return;
    }
    newProject.ShouldNotBeSameAs(project);
    var newName = Guid.NewGuid().ToString();
    newProject.UpdateName(ProjectName.From(newName));

    // Update the item
    await repository.UpdateAsync(newProject, cancellationToken);

    // Fetch the updated item
    var updatedItem = (await repository.ListAsync(cancellationToken))
        .FirstOrDefault(project => project.Name == newName);

    updatedItem.ShouldNotBeNull();
    (updatedItem?.Name).ShouldNotBe(project.Name);
    (updatedItem?.Id).ShouldBe(newProject.Id);
  }
}
