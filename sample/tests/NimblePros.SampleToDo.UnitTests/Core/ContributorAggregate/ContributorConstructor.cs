using NimblePros.SampleToDo.Core.ContributorAggregate;

namespace NimblePros.SampleToDo.UnitTests.Core.ContributorAggregate;

public class ContributorConstructor
{
  private readonly string _testName = "test name";
  private Contributor? _testContributor;

  private Contributor CreateContributor()
  {
    return new Contributor(ContributorName.From(_testName));
  }

  [Fact]
  public void InitializesName()
  {
    _testContributor = CreateContributor();

    _testContributor.Name.Value.ShouldBe(_testName);
  }
}

public class ContributorUpdateName
{
  private readonly string _testName = "new name";
  private Contributor? _testContributor;

  private Contributor CreateContributor()
  {
    return new Contributor(ContributorName.From(_testName));
  }

  [Fact]
  public void DoesNothingGivenSameName()
  {
    _testContributor = CreateContributor();
    var initialEvents = _testContributor.DomainEvents.Count;

    var initialHash = _testContributor.GetHashCode();

    _testContributor.UpdateName(ContributorName.From(_testName));

    _testContributor.GetHashCode().ShouldBe(initialHash);
    _testContributor.DomainEvents.Count.ShouldBe(initialEvents);
  }

  [Fact]
  public void UpdatesNameAndRegistersEventGivenNewName()
  {
    _testContributor = CreateContributor();
    var initialEvents = _testContributor.DomainEvents.Count;
    string newName = "A whole new name";

    _testContributor.UpdateName(ContributorName.From(newName));

    _testContributor.Name.Value.ShouldBe(newName);
    _testContributor.DomainEvents.ShouldHaveSingleItem();
  }
}
