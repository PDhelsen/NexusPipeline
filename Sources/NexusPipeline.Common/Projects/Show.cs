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
			if (!ProjectUtils.AssertProjectArg(context, args, out var path))
			{
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				});
			}

			ProcessStartInfo start = new ProcessStartInfo()
			{
				FileName = "explorer.exe",
				ArgumentList = { path },
			};

			Process.Start(start);

			return Task.FromResult(new ProjectResult
			{
				Status = Status.Succeeded,
				Path = path
			});
		}
	}
}
