namespace Chickensoft.GodotEnv.Features.Config.Commands;

using System.Threading.Tasks;
using Chickensoft.GodotEnv.Common.Models;
using CliFx;
using CliFx.Attributes;
using CliFx.Exceptions;
using CliFx.Infrastructure;

[Command("config", Description = "Manage godotenv configuration.")]
public class ConfigCommand : ICommand, ICliCommand
{
  public IExecutionContext ExecutionContext { get; set; }

  public ConfigCommand(IExecutionContext executionContext)
  {
    ExecutionContext = executionContext;
  }

  public ValueTask ExecuteAsync(IConsole console) =>
    throw new CommandException(
      "Please use a subcommand to manage configuration.",
      exitCode: 0,
      showHelp: true
    );
}
