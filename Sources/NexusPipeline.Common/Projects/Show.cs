using NexusPipeline.Commands;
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

		public Show(IConfigurations configurations)
		{
			_configurations = configurations;
		}

		protected override Task<ProjectResult> Execute(ExecutorContext context, ProjectArgs? args)
		{
			Paths paths = new Paths(args?.Path ?? string.Empty);
			if (args == null || string.IsNullOrEmpty(args.Path) || !paths.IsValid())
			{
				context.RecordMessage("Invalid project arguments");
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				});
			}

			ProcessStartInfo start = new ProcessStartInfo()
			{
				FileName = "explorer.exe",
				ArgumentList = { args.Path },
			};

			Process.Start(start);

			return Task.FromResult(new ProjectResult
			{
				Status = Status.Succeeded,
				Path = args.Path
			});
		}
	}
}
