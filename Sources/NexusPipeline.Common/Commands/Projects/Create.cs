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
			{ "Project.pipeline", "Configs/Pipeline/Project.pipeline" },
			{ "Solution.lua", "Configs/Solution/Solution.lua" },
			{ "Solution.py", "Configs/Solution/Solution.py" },
		};

		private readonly IConfigurations _configurations;

		public Create(IConfigurations configurations)
		{
			_configurations = configurations;
		}

		protected override Task<ProjectResult> Execute(ExecutorContext context, ProjectArgs? args)
		{
			if (args == null || string.IsNullOrWhiteSpace(args.Path))
			{
				context.RecordMessage("Invalid project arguments");
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				});
			}

			Paths paths = new Paths(args.Path);
			paths.Create(true, true);

			var template = Path.Combine(context.Pipeline.Root, "Assets", "Templates");
			foreach (var (file, target) in Files)
			{
				var source = Path.Combine(template, file);
				var destination = Path.Combine(paths.Root, target);
				Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
				File.Copy(source, destination);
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
