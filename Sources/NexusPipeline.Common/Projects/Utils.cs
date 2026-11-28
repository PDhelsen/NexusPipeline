using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Utils;
using System.Net.NetworkInformation;


namespace NexusPipeline.Common.Projects
{
	public class ProjectArgs : CommandArgs
	{
		[CommandArgument] public string Path { get; init; } = string.Empty;
	}

	public class ProjectResult : CommandResult
	{
		[CommandResult] public string Path { get; init; } = string.Empty;
	}

	public static class ProjectUtils
	{
		public static bool AssertProjectArg(ExecutorContext context, ProjectArgs? args, out string path, bool skipExistCheck = false)
		{
			path = string.Empty;
			if (args == null || string.IsNullOrEmpty(args.Path))
			{
				context.RecordMessage("Invalid project arguments");
				return false;
			}

			if (!skipExistCheck)
			{
				Paths paths = new Paths(args.Path);
				if (!paths.IsValid())
				{
					context.RecordMessage("Invalid path. This is not a Nexus project root directory");
					return false;
				}
			}

			path = args.Path;
			return true;
		}
	}
}
