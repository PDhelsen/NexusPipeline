using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Projects
{
	public class ProjectCleanupArgs : CommandArgs
	{
		[CommandArgument] public string Folders { get; init; } = ".vs;builds;cooked;saved;temp";
		[CommandArgument] public string Files { get; init; } = "";
		[CommandArgument] public string Extensions { get; init; } = "sln;vcxproj;vcxproj.filters;vcxproj.user;csproj;csproj.user;props";
	}

	[Command("project.cleanup")]
	public class Cleanup : Command<ProjectResult, ProjectCleanupArgs>
	{
		protected override Task<ProjectResult> Execute(ExecutorContext context, ProjectCleanupArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid project arguments");
				return Task.FromResult(new ProjectResult
				{
					Status = Status.Failed,
					Path = string.Empty
				});
			}

			var folders = Parser.ParseCommandArgArray(args.Folders);
			foreach (var folder in folders)
			{
				var target = Path.Combine(context.Project.Root, folder);
				context.RecordFile(target);
				if (Directory.Exists(target))
				{
					Directory.Delete(target, true);
				}
			}

			var files = Parser.ParseCommandArgArray(args.Files);
			foreach (var file in files)
			{
				var target = Path.Combine(context.Project.Root, file);
				context.RecordFile(target);
				if (File.Exists(target))
				{
					File.Delete(target);
				}
			}

			var extensions = Parser.ParseCommandArgArray(args.Extensions);
			foreach (var extension in extensions)
			{
				var targets = Directory.GetFiles(context.Project.Root, $"*.{extension}", SearchOption.AllDirectories);
				foreach (var target in targets)
				{
					context.RecordFile(target);
					if (File.Exists(target))
					{
						File.Delete(target);
					}
				}
			}

			return Task.FromResult(new ProjectResult
			{
				Status = Status.Succeeded,
				Path = context.Project.Root
			});
		}
	}
}
