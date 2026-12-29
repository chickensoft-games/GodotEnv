namespace Chickensoft.GodotEnv.Features.Addons.Commands;

using System.Threading.Tasks;
using Chickensoft.GodotEnv.Common.Models;
using CliFx;
using CliFx.Attributes;
using CliFx.Exceptions;
using CliFx.Infrastructure;

[Command("addons", Description = "Manage addons for a Godot project.")]
public class AddonsCommand : ICommand, ICliCommand
{
  public IExecutionContext ExecutionContext { get; set; } = default!;

  public AddonsCommand(IExecutionContext context)
  {
    ExecutionContext = context;
  }

  public ValueTask ExecuteAsync(IConsole console) =>
    throw new CommandException(
      "Please use a subcommand to manage addons.",
      exitCode: 0,
      showHelp: true
    );
}
