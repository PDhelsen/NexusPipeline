using NexusPipeline.Commands;

namespace NexusPipeline.Common.Commands.Projects
{
	public class ProjectArgs : CommandArgs
	{
		[CommandArgument] public string Path { get; init; } = string.Empty;
	}

	public class ProjectResult : CommandResult
	{
		[CommandResult] public string Path { get; init; } = string.Empty;
	}

	public static class Utils
	{
		public const string DefaultCleanupFolders = ".vs;builds;cooked;saved;temp";
		public const string DefaultCleanupFiles = "";
		public const string DefaultCleanupExtensions = ".sln;.vcxproj;.vcxproj.filters;.vcxproj.user;.csproj;.csproj.user;.props";
	}
}
