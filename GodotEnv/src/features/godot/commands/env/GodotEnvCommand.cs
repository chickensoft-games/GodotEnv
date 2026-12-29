namespace Chickensoft.GodotEnv.Features.Godot.Commands;

using System.Threading.Tasks;
using Chickensoft.GodotEnv.Common.Models;
using CliFx;
using CliFx.Attributes;
using CliFx.Exceptions;
using CliFx.Infrastructure;

[Command(
  "godot env",
  Description = "Manage the GODOT environment variable and get the symlink " +
    "path to the active version of Godot."
)]
public class GodotEnvCommand : ICommand, ICliCommand
{
  public IExecutionContext ExecutionContext { get; set; } = default!;

  public GodotEnvCommand(IExecutionContext context)
  {
    ExecutionContext = context;
  }

  public ValueTask ExecuteAsync(IConsole console) =>
    throw new CommandException(
      "Please use a subcommand to manage the Godot environment.",
      exitCode: 0,
      showHelp: true
    );
}
