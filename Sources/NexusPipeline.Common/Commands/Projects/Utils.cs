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
}
