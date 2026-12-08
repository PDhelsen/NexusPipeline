using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusPipeline.Common.Commands.Projects
{
	[Command("project.delete")]
	public sealed class Delete : Command<ProjectResult, ProjectArgs>
	{
		private readonly IConfigurations _configurations;
		private readonly IInput _input;

		public Delete(IConfigurations configurations, IInput input)
		{
			_configurations = configurations;
			_input = input;
		}

		protected override async Task<ProjectResult> Execute(ExecutorContext context, ProjectArgs? args)
		{
			Paths paths = new Paths(args?.Path ?? string.Empty);
			if (args == null || string.IsNullOrWhiteSpace(paths.Root) || !paths.IsValid())
			{
				context.RecordMessage("Invalid project arguments");
				return new ProjectResult
				{
					Status = Status.Failed,
					Path = paths.Root
				};
			}

			bool confirmed = await _input.GetConfirmation($"Are you sure you want to delete the project at {paths.Root}");
			if (!confirmed)
			{
				context.RecordMessage("Not confirmed by the user");
				return new ProjectResult
				{
					Status = Status.Cancelled,
					Path = paths.Root
				};
			}

			_configurations.RemoveProject(paths.Root);
			_configurations.Save();

			Directory.Delete(paths.Root, true);

			return new ProjectResult
			{
				Status = Status.Succeeded,
				Path = paths.Root
			};
		}
	}
}
