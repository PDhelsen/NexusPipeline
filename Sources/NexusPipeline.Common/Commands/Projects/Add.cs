using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Projects
{
	[Command("project.add")]
	public sealed class Add : Command<ProjectResult, ProjectArgs>
	{
		private readonly IConfigurations _configurations;

		public Add(IConfigurations configurations)
		{
			_configurations = configurations;
		}

		protected override Task<ProjectResult> Execute(ExecutorContext context, ProjectArgs? args)
		{
			Paths paths = new Paths(args?.Path ?? string.Empty);
			if (args == null || string.IsNullOrWhiteSpace(paths.Root) || !paths.IsValid())
			{
				context.RecordMessage("Invalid project arguments");
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = paths.Root
				});
			}

			_configurations.AddProject(paths.Root);
			_configurations.Save();

			return Task.FromResult(new ProjectResult
			{
				Status = Status.Succeeded,
				Path = paths.Root
			});
		}
	}
}
