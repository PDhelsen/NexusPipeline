using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Projects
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
			if (!ProjectUtils.AssertProjectArg(context, args, out var path))
			{
				return new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				};
			}

			bool confirmed = await _input.GetConfirmation($"Are you sure you want to delete the project at {path}");
			if (!confirmed)
			{
				context.RecordMessage("Not confirmed by the user");
				return new ProjectResult
				{
					Status = Status.Cancelled,
					Path = string.Empty
				};
			}

			_configurations.RemoveProject(path);
			_configurations.Save();

			Directory.Delete(path, true);

			return new ProjectResult
			{
				Status = Status.Succeeded,
				Path = path
			};
		}
	}
}
