using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Process
{
	public class RunArgs : CommandArgs
	{
		[CommandArgument] public string Target { get; init; } = "";
		[CommandArgument] public string Arguments { get; init; } = "";
		[CommandArgument] public bool NoWindow { get; init; } = true;
		[CommandArgument] public bool RedirectOutput { get; init; } = true;
		[CommandArgument] public bool Wait { get; init; } = true;

	}

	[Command("process.run")]
	public class Run : Command<DefaultResult, RunArgs>
	{
		private readonly IProcess _process;

		public Run(IProcess process)
		{
			_process = process;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, RunArgs? args)
		{
			if (args == null || string.IsNullOrWhiteSpace(args.Target) || context.Project == null)
			{
				context.RecordMessage("Invalid run arguments or Target is not found");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var paths = new Paths(context.Project.Root);
			ProcessInfo info = new ProcessInfo
			{
				Command = Path.Combine(paths.Builds, "artifacts", args.Target),
				Arguments = args.Arguments,
				WorkingDir = string.Empty,
				Environment = string.Empty,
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
