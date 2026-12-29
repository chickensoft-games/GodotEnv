namespace Chickensoft.GodotEnv.Features.Godot.Commands;

using System.Threading.Tasks;
using Chickensoft.GodotEnv.Common.Models;
using CliFx;
using CliFx.Attributes;
using CliFx.Exceptions;
using CliFx.Infrastructure;

[Command(
  "godot cache",
  Description = "Manage the Godot installation cache."
)]
public class GodotCacheCommand : ICommand, ICliCommand
{
  public IExecutionContext ExecutionContext { get; set; } = default!;

  public GodotCacheCommand(IExecutionContext context)
  {
    ExecutionContext = context;
  }

  public ValueTask ExecuteAsync(IConsole console) =>
    throw new CommandException(
      "Please use a subcommand to manage the Godot installations cache.",
      exitCode: 0,
      showHelp: true
    );
}
