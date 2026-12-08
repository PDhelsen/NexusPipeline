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
			if (args == null || string.IsNullOrEmpty(args.Path) || !paths.IsValid())
			{
				context.RecordMessage("Invalid project arguments");
				return new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				};
			}

			bool confirmed = await _input.GetConfirmation($"Are you sure you want to delete the project at {args.Path}");
			if (!confirmed)
			{
				context.RecordMessage("Not confirmed by the user");
				return new ProjectResult
				{
					Status = Status.Cancelled,
					Path = string.Empty
				};
			}

			_configurations.RemoveProject(args.Path);
			_configurations.Save();

			Directory.Delete(args.Path, true);

			return new ProjectResult
			{
				Status = Status.Succeeded,
				Path = args.Path
			};
		}
	}
}
