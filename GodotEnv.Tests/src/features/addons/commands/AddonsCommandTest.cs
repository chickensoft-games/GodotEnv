namespace Chickensoft.GodotEnv.Tests;

using System.Threading.Tasks;
using Chickensoft.GodotEnv.Common.Models;
using Chickensoft.GodotEnv.Features.Addons.Commands;
using CliFx.Exceptions;
using CliFx.Infrastructure;
using Moq;
using Shouldly;
using Xunit;

public class AddonsCommandTest
{
  [Fact]
  public async Task ShowsHelp()
  {
    var context = new Mock<IExecutionContext>();
    var console = new FakeInMemoryConsole();

    var addonCommand = new AddonsCommand(context.Object);

    var exception = await Should.ThrowAsync<CommandException>(
      async () => await addonCommand.ExecuteAsync(console)
    );

    exception.Message.ShouldBe("Please use a subcommand to manage addons.");
    exception.ExitCode.ShouldBe(0);
    exception.ShowHelp.ShouldBeTrue();
  }
}
