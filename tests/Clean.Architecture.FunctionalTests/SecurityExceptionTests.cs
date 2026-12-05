using Clean.Architecture.Web.Configurations;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;

namespace Clean.Architecture.FunctionalTests;

public class SecurityExceptionTests
{
  [Fact]
  public async Task ProductionExceptionResponseDoesNotExposeInternalDetails()
  {
    var builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
      EnvironmentName = Environments.Production
    });
    builder.WebHost.UseTestServer();
    builder.Configuration["Database:ApplyMigrationsOnStartup"] = "false";
    builder.Services.AddFastEndpoints(options =>
    {
      options.Assemblies = new[] { typeof(SecurityRegressionEndpoint).Assembly };
      options.Filter = type => type == typeof(SecurityRegressionEndpoint);
    });
    await using var app = builder.Build();
    await app.UseAppMiddlewareAndSeedDatabase();
    await app.StartAsync(TestContext.Current.CancellationToken);
    using var client = app.GetTestClient();
    using var response = await client.GetAsync("https://localhost/security-regression",
      TestContext.Current.CancellationToken);
    response.StatusCode.ShouldBe(System.Net.HttpStatusCode.InternalServerError);
    var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
    body.ShouldNotContain(SecurityRegressionEndpoint.SensitiveDetail);
  }
}

public sealed class SecurityRegressionEndpoint : EndpointWithoutRequest
{
  public const string SensitiveDetail = "internal-security-regression-marker";

  public override void Configure()
  {
    Get("/security-regression");
    AllowAnonymous();
  }

  public override Task HandleAsync(CancellationToken ct) =>
    Task.FromException(new InvalidOperationException(SensitiveDetail));
}
