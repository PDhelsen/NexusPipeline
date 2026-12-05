using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Process
{
	public class TerminalArgs : CommandArgs
	{
		[CommandArgument] public string Command { get; init; } = "";
		[CommandArgument] public string Arguments { get; init; } = "";
		[CommandArgument] public string WorkingDir { get; init; } = "";
		[CommandArgument] public string Environment { get; init; } = "";
		[CommandArgument] public bool NoWindow { get; init; } = true;
		[CommandArgument] public bool RedirectOutput { get; init; } = true;
		[CommandArgument] public bool Wait { get; init; } = true;
	}

	[Command("process.terminal")]
	public class Terminal : Command<DefaultResult, TerminalArgs>
	{
		private readonly IProcess _process;

		public Terminal(IProcess process)
		{
			_process = process;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, TerminalArgs? args)
		{
			if (args == null || string.IsNullOrWhiteSpace(args.Command))
			{
				context.RecordMessage("Invalid terminal arguments");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			ProcessInfo info = new ProcessInfo
			{
				Command = args.Command,
				Arguments = args.Arguments,
				WorkingDir = args.WorkingDir,
				Environment = args.Environment,
				NoWindow = args.NoWindow,
				RedirectOutput = args.RedirectOutput,
				Wait = args.Wait,
			};

			var exitCode = await _process.Execute(info, context);
			var status = StatusExtension.GetRelatedStatus(exitCode);

			return new DefaultResult
			{
				Status = status,
				ExitCode = exitCode
			};
		}
	}
}
