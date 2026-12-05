using NexusPipeline.Commands;

namespace NexusPipeline.Common.Process
{
	public class ProcessResult : CommandResult
	{
		[CommandResult] public int ExitCode { get; init; }
	}
}
