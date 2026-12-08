using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Projects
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
			if (args == null || string.IsNullOrEmpty(args.Path))
			{
				context.RecordMessage("Invalid project arguments");
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				});
			}

			Paths paths = new Paths(args.Path);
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

			_configurations.AddProject(args.Path);
			_configurations.Save();

			return Task.FromResult(new ProjectResult
			{
				Status = Status.Succeeded,
				Path = args.Path
			});
		}
	}
}
