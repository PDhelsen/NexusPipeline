using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusPipeline.Common.Commands.Generate
{
	public class SolutionArgs : CommandArgs
	{
		[CommandArgument] public string Ide { get; init; } = Utils.DefaultIde;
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

			var cppPath = Path.Combine(context.Paths.Configs, "Solution", "Solution.lua");
			if (File.Exists(cppPath))
			{
				context.User.Programs.TryGetValue("Premake", out var premake);
				ProcessInfo info = new ProcessInfo
				{
					Command = premake!,
					Arguments = $"{args.Ide} --file={cppPath} --verbose",
					NoWindow = true,
					Wait = true,
					RedirectOutput = true,
				};

				var result = await _process.Execute(info, context.Project, context.GetCancellable());
				var status = result.ExitCode.GetRelatedStatus();
				if (status != Status.Succeeded)
				{
					context.Quit();
				}
			}

			var csharpPath = Path.Combine(context.Paths.Configs, "Solution", "Solution.py");
			if (File.Exists(csharpPath))
			{
				context.User.Programs.TryGetValue("Python", out var python);
				ProcessInfo info = new ProcessInfo
				{
					Command = python!,
					Arguments = csharpPath,
					Environment = $"PYTHONPATH={Path.Combine(context.Pipeline.Root, "Scripts")}",
					NoWindow = true,
					Wait = true,
					RedirectOutput = true,
				};

				var result = await _process.Execute(info, context.Project, context.GetCancellable());
				var status = result.ExitCode.GetRelatedStatus();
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
