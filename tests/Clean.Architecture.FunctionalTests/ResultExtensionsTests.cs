using Ardalis.Result;
using Clean.Architecture.Web.Extensions;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Clean.Architecture.FunctionalTests;

public class ResultExtensionsTests
{
  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public void RejectsNullResult(bool isUpdate)
  {
    Should.Throw<ArgumentNullException>(() => Map(null!, value => value, isUpdate))
      .ParamName.ShouldBe("result");
  }

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public void RejectsNullMapper(bool isUpdate)
  {
    Should.Throw<ArgumentNullException>(() => Map(Result<string>.Success("value"), null!, isUpdate))
      .ParamName.ShouldBe("mapResponse");
  }

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public void MapsSuccessfulResult(bool isUpdate)
  {
    var response = Map(Result<string>.Success("value"), value => $"mapped {value}", isUpdate);
    response.Result.ShouldBeOfType<Ok<string>>().Value.ShouldBe("mapped value");
  }

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public void DoesNotMapNotFoundResult(bool isUpdate)
  {
    var response = Map(Result<string>.NotFound(),
      _ => throw new InvalidOperationException("The mapper must not run."), isUpdate);
    response.Result.ShouldBeOfType<NotFound>();
  }

  private static Results<Ok<string>, NotFound, ProblemHttpResult> Map(
    Result<string> result, Func<string, string> mapper, bool isUpdate)
    => isUpdate ? result.ToUpdateResult(mapper) : result.ToGetByIdResult(mapper);
}
