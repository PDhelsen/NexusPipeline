using NexusPipeline.Commands;
using NexusPipeline.Common.Process;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Utils;
using System.Diagnostics;

namespace NexusPipeline.Common.Projects
{
	[Command("project.show")]
	public sealed class Show : Command<ProjectResult, ProjectArgs>
	{
		private readonly IConfigurations _configurations;
		private readonly IExecutor _executor;

		public Show(IConfigurations configurations, IExecutor executor)
		{
			_configurations = configurations;
			_executor = executor;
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

			TerminalArgs info = new TerminalArgs()
			{
				Command = "explorer.exe",
				Arguments = args.Path,
			};
			var result = await _executor.Execute<Terminal, TerminalResult, TerminalArgs>(info, context.GetCancellable(), context.GetToken());

			return new ProjectResult
			{
				Status = result.Status,
				Path = args.Path
			};
		}
	}
}
