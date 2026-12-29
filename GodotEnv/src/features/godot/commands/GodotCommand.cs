namespace Chickensoft.GodotEnv.Features.Addons.Commands;

using System.Threading.Tasks;
using Chickensoft.GodotEnv.Common.Models;
using CliFx;
using CliFx.Attributes;
using CliFx.Exceptions;
using CliFx.Infrastructure;

[Command("godot", Description = "Manage Godot installations.")]
public class GodotCommand : ICommand, ICliCommand
{
  public IExecutionContext ExecutionContext { get; set; } = default!;

  public GodotCommand(IExecutionContext context)
  {
    ExecutionContext = context;
  }

  public ValueTask ExecuteAsync(IConsole console) =>
    throw new CommandException(
      "Please use a subcommand to manage Godot installations.",
      exitCode: 0,
      showHelp: true
    );
}
