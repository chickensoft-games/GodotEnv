namespace Chickensoft.GodotEnv.Tests.Features.Config.Commands;

using System.Threading.Tasks;
using Chickensoft.GodotEnv.Common.Models;
using Chickensoft.GodotEnv.Features.Config.Commands;
using CliFx.Exceptions;
using CliFx.Infrastructure;
using Moq;
using Shouldly;
using Xunit;

public class ConfigCommandTest
{
  [Fact]
  public async Task ShowsHelp()
  {
    var context = new Mock<IExecutionContext>();
    var console = new FakeInMemoryConsole();

    var configCommand = new ConfigCommand(context.Object);

    var exception = await Should.ThrowAsync<CommandException>(
      async () => await configCommand.ExecuteAsync(console)
    );

    exception.Message.ShouldBe(
      "Please use a subcommand to manage configuration."
    );
    exception.ExitCode.ShouldBe(0);
    exception.ShowHelp.ShouldBeTrue();
  }
}
