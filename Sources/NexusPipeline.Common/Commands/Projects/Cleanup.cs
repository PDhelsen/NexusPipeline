using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Projects
{
	public class ProjectCleanupArgs : CommandArgs
	{
		[CommandArgument] public string Folders { get; init; } = Utils.DefaultCleanupFolders;
		[CommandArgument] public string Files { get; init; } = Utils.DefaultCleanupFiles;
		[CommandArgument] public string Extensions { get; init; } = Utils.DefaultCleanupExtensions;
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
				var target = Path.Combine(context.Paths.Root, folder);
				try
				{
					if (Directory.Exists(target))
					{
						Directory.Delete(target, true);
						context.RecordFile(target);
					}
				}
				catch
				{
					context.RecordMessage($"Failed to delete {target}");
				}
			}

			var files = Parser.ParseCommandArgArray(args.Files);
			foreach (var file in files)
			{
				var target = Path.Combine(context.Paths.Root, file);
				try
				{
					if (File.Exists(target))
					{
						File.Delete(target);
						context.RecordFile(target);
					}
				}
				catch
				{
					context.RecordMessage($"Failed to delete {target}");
				}
			}

			var extensions = Parser.ParseCommandArgArray(args.Extensions);
			foreach (var target in Directory.GetFiles(context.Paths.Root, "*", SearchOption.AllDirectories))
			{
				var extension = Path.GetExtension(target);
				if (extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
				{
					try
					{
						if (File.Exists(target))
						{
							File.Delete(target);
							context.RecordFile(target);
						}
					}
					catch
					{
						context.RecordMessage($"Failed to delete {extension}");
					}
				}
			}

			foreach (var source in Directory.EnumerateDirectories(context.Paths.Sources))
			{

				var bin = Path.Combine(source, "bin");
				var obj = Path.Combine(source, "obj");
				try
				{
					if (Directory.Exists(bin))
					{
						Directory.Delete(bin, true);
						context.RecordFile(bin);
					}
					if (Directory.Exists(obj))
					{
						Directory.Delete(obj, true);
						context.RecordFile(obj);
					}
				}
				catch
				{
					context.RecordMessage($"Failed to delete {bin} or {obj}");
				}
			}

			return Task.FromResult(new ProjectResult
			{
				Status = Status.Succeeded,
				Path = context.Paths.Root
			});
		}
	}
}
