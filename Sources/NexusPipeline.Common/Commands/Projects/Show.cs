using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusPipeline.Common.Commands.Projects
{
	[Command("project.show")]
	public sealed class Show : Command<ProjectResult, ProjectArgs>
	{
		private readonly IProcess _process;

		public Show(IProcess process)
		{
			_process = process;
		}

		protected override async Task<ProjectResult> Execute(ExecutorContext context, ProjectArgs? args)
		{
			Paths paths = new Paths(!string.IsNullOrWhiteSpace(args?.Path) ? args.Path : context.Paths.Root);
			if (args == null || string.IsNullOrWhiteSpace(paths.Root) || !paths.IsValid())
			{
				context.RecordMessage("Invalid project arguments");
				return new ProjectResult
				{
					Status = Status.Failed,
					Path = paths.Root
				};
			}

			ProcessInfo info = new ProcessInfo
			{
				Command = "explorer.exe",
				Arguments = Path.GetFullPath(paths.Root)
			};

			var result = await _process.Execute(info, context.Project, context.GetCancelToken());
			var exitCode = result.ExitCode;
			if (exitCode == 1)
			{
				exitCode = 0; //Explorer exit 1 still works.
			}

			var status = exitCode.GetRelatedStatus();

			return new ProjectResult
			{
				Status = status,
				ExitCode = exitCode,
				Path = paths.Root
			};
		}
	}
}
