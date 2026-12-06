using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Generate
{
	public class SolutionArgs : CommandArgs
	{
		[CommandArgument] public string Ide { get; init; } = "vs2022";
	}

	[Command("generate.solution")]
	public class Solution : Command<DefaultResult, SolutionArgs>
	{
		private readonly IProcess _process;

		public Solution(IProcess process)
		{
			_process = process;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, SolutionArgs? args)
		{
			if (args == null || context.Project == null || !context.User.Programs.TryGetValue("Premake", out var premake))
			{
				context.RecordMessage("Invalid solution argument or project or Premake not found");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var paths = new Paths(context.Project.Root);
			ProcessInfo info = new ProcessInfo
			{
				Command = premake,
				Arguments = $"{args.Ide} --file={Path.Combine(paths.Scripts, "Solution", "Solution.lua")} --verbose",
				NoWindow = true,
				RedirectOutput = true,
				Wait = true,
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
