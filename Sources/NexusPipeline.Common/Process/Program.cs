using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Process
{
	public class ProgramArgs : CommandArgs
	{
		[CommandArgument] public string Command { get; init; } = "";
		[CommandArgument] public string Arguments { get; init; } = "";
		[CommandArgument] public string WorkingDir { get; init; } = "";
		[CommandArgument] public string Environment { get; init; } = "";
	}

	[Command("process.program")]
	public class Program : CommandWorkflow<TerminalResult, ProgramArgs>
	{
		public Program(IExecutor executor) : base(executor)
		{
		}

		protected override async Task<TerminalResult> Execute(ExecutorContext context, ProgramArgs? args)
		{
			if (args == null || !context.User.Programs.TryGetValue(args.Command, out var program) || string.IsNullOrWhiteSpace(program))
			{
				context.RecordMessage("Invalid program arguments");
				return new TerminalResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			TerminalArgs info = new TerminalArgs()
			{
				Command = program,
				Arguments = args.Arguments,
				WorkingDir = args.WorkingDir,
				Environment = args.Environment,
				RedirectOutput = false,
				Wait = false,
			};
			var result = await _executor.Execute<Terminal, TerminalResult, TerminalArgs>(info, context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			return result.Result!;
		}
	}
}
