using NexusPipeline.Commands;
using NexusPipeline.Execution;

using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusPipeline.Common.Commands.Process
{
	public class ProgramArgs : CommandArgs
	{
		[CommandArgument] public string Command { get; init; } = "";
		[CommandArgument] public string Arguments { get; init; } = "";
		[CommandArgument] public string WorkingDir { get; init; } = "";
		[CommandArgument] public string Environment { get; init; } = "";
	}

	[Command("process.program")]
	public class Program : Command<DefaultResult, ProgramArgs>
	{
		private readonly IProcess _process;

		public Program(IProcess process)
		{
			_process = process;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, ProgramArgs? args)
		{
			if (args == null || !context.User.Programs.TryGetValue(args.Command, out var program) || string.IsNullOrWhiteSpace(program))
			{
				context.RecordMessage("Invalid program arguments or program is not found");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			ProcessInfo info = new ProcessInfo
			{
				Command = program,
				Arguments = args.Arguments,
				WorkingDir = args.WorkingDir,
				Environment = args.Environment,
				NoWindow = false,
				Wait = false,
				RedirectOutput = false,
			};

			var result = await _process.Execute(info, context.Project, context.GetCancellable());
			var status = result.ExitCode.GetRelatedStatus();

			return new DefaultResult
			{
				Status = status,
				ExitCode = result.ExitCode
			};
		}
	}
}
