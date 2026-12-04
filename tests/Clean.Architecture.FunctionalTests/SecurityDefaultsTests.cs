using Clean.Architecture.Infrastructure.Email;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Shouldly;

namespace Clean.Architecture.FunctionalTests;

public class SecurityDefaultsTests
{
  [Fact]
  public void SmtpRequiresStartTlsByDefault()
  {
    var options = new MailserverConfiguration();

    options.SecureSocketOptions.ShouldBe(SecureSocketOptions.StartTls);
    options.Username.ShouldBeNull();
    options.Password.ShouldBeNull();
  }

  [Fact]
  public void SmtpConfigurationBindsHostnameAndExplicitTransportSecurity()
  {
    var configuration = new ConfigurationBuilder()
      .AddInMemoryCollection(new Dictionary<string, string?>
      {
        ["Mailserver:Hostname"] = "smtp.example.invalid",
        ["Mailserver:Port"] = "587",
        ["Mailserver:SecureSocketOptions"] = "StartTls",
        ["Mailserver:Username"] = "test-user"
      })
      .Build();

    var options = configuration.GetSection("Mailserver").Get<MailserverConfiguration>();
    options.ShouldNotBeNull();
    options.Hostname.ShouldBe("smtp.example.invalid");
    options.Port.ShouldBe(587);
    options.SecureSocketOptions.ShouldBe(SecureSocketOptions.StartTls);
    options.Username.ShouldBe("test-user");
  }
}
