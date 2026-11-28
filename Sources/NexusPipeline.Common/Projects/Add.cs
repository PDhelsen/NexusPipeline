using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Projects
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
			if (!ProjectUtils.AssertProjectArg(context, args, out var path))
			{
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				});
			}

			_configurations.AddProject(path);
			_configurations.Save();

			return Task.FromResult(new ProjectResult
			{
				Status = Status.Succeeded,
				Path = path
			});
		}
	}
}
