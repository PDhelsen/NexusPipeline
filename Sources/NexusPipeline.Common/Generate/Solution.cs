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
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid solution argument or project");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var paths = new Paths(context.Project.Root);

			var cppPath = Path.Combine(paths.Scripts, "Solution", "Solution.lua");
			if (File.Exists(cppPath))
			{
				context.User.Programs.TryGetValue("Premake", out var premake);
				ProcessInfo info = new ProcessInfo
				{
					Command = premake!,
					Arguments = $"{args.Ide} --file={cppPath} --verbose",
					NoWindow = true,
					RedirectOutput = true,
					Wait = true,
				};

				var exitCode = await _process.Execute(info, context);
				var status = StatusExtension.GetRelatedStatus(exitCode);
				if (status != Status.Succeeded)
				{
					context.Quit();
				}
			}

			var csharpPath = Path.Combine(paths.Scripts, "Solution", "Solution.py");
			if (File.Exists(csharpPath))
			{
				context.User.Programs.TryGetValue("Python", out var python);
				ProcessInfo info = new ProcessInfo
				{
					Command = python!,
					Arguments = csharpPath,
					Environment = $"PYTHONPATH={new Paths(context.Pipeline.Root).Scripts}",
					NoWindow = true,
					RedirectOutput = true,
					Wait = true,
				};

				var exitCode = await _process.Execute(info, context);
				var status = StatusExtension.GetRelatedStatus(exitCode);
				if (status != Status.Succeeded)
				{
					context.Quit();
				}
			}

			return new DefaultResult
			{
				Status = Status.Succeeded,
			};
		}
	}
}
