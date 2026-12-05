using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Projects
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
			Paths paths = new Paths(args?.Path ?? string.Empty);
			if (args == null || string.IsNullOrEmpty(args.Path) || !paths.IsValid())
			{
				context.RecordMessage("Invalid project arguments");
				return new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				};
			}

			ProcessInfo info = new ProcessInfo
			{
				Command = "explorer.exe",
				Arguments = args.Path
			};

			var exitCode = await _process.Execute(info, context);
			var status = StatusExtension.GetRelatedStatus(exitCode);

			return new ProjectResult
			{
				Status = status,
				ExitCode = exitCode,
				Path = args.Path
			};
		}
	}
}
