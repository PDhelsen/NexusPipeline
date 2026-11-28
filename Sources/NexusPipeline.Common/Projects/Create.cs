using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Projects
{
	[Command("project.create")]
	public sealed class Create : Command<ProjectResult, ProjectArgs>
	{
		private static readonly Dictionary<string, string> Files = new Dictionary<string, string>
		{
			{ ".editorconfig", ".editorconfig" },
			{ ".gitignore", ".gitignore" },
			{ "README.md", "README.md" },
			{ "Project.pipeline", "Configs/Project.pipeline" },
		};

		private readonly IConfigurations _configurations;

		public Create(IConfigurations configurations)
		{
			_configurations = configurations;
		}

		protected override Task<ProjectResult> Execute(ExecutorContext context, ProjectArgs? args)
		{
			if (!ProjectUtils.AssertProjectArg(context, args, out var path, skipExistCheck: true))
			{
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				});
			}

			Paths paths = new Paths(path);
			Directory.CreateDirectory(paths.Root);
			Directory.CreateDirectory(paths.Assets);
			Directory.CreateDirectory(paths.Configs);
			Directory.CreateDirectory(paths.Libraries);
			Directory.CreateDirectory(paths.Resources);
			Directory.CreateDirectory(paths.Scripts);
			Directory.CreateDirectory(paths.Sources);

			var template = Path.Combine(context.Pipeline.Root, "Assets", "Templates");
			foreach (var (file, target) in Files)
			{
				var source = Path.Combine(template, file);
				var destination = Path.Combine(paths.Root, target);
				File.Copy(source, destination);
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
