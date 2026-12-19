using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusPipeline.Common.Commands.Process
{
	public class RunArgs : CommandArgs
	{
		[CommandArgument] public string Target { get; init; } = "";
		[CommandArgument] public string Arguments { get; init; } = "";
		[CommandArgument] public bool Package { get; init; } = false;
		[CommandArgument] public bool NoWindow { get; init; } = true;
		[CommandArgument] public bool Wait { get; init; } = true;
		[CommandArgument] public bool RedirectOutput { get; init; } = true;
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

			var directory = Path.Combine(context.Paths.Builds, args.Package ? "package" : "artifacts");
			var workingDir = args.Package ? directory : context.Project.Root;

			ProcessInfo info = new ProcessInfo
			{
				Command = Path.Combine(directory, args.Target),
				Arguments = args.Arguments,
				WorkingDir = workingDir,
				Environment = string.Empty,
				NoWindow = args.NoWindow,
				Wait = args.Wait,
				RedirectOutput = args.RedirectOutput,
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
