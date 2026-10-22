using NexusPipeline.Commands;
using NexusPipeline.Utils;

namespace NexusPipeline.Pipeline
{
	public class PipelineResult
	{
		public readonly Status Status;
		public readonly int ExitCode;
		public readonly string Message;
		public readonly IReadOnlyCollection<string> Files;
		public readonly CommandResult? Result;

		public PipelineResult(Status status, int exitCode, string message, IReadOnlyCollection<string> files, CommandResult? result = null)
		{
			Status = status;
			ExitCode = exitCode;
			Message = message;
			Files = files;
			Result = result;
		}
	};

	public class PipelineResult<T> : PipelineResult where T : CommandResult
	{
		public T? GetResult() => Result != null ? (T)Result : null;

		public PipelineResult(PipelineResult result)
			: base(result.Status, result.ExitCode, result.Message, result.Files, result.Result)
		{
		}

		public PipelineResult(Status status, int exitCode, string message, IReadOnlyCollection<string> files, T? result = null)
			: base(status, exitCode, message, files, result)
		{
		}
	}
}
