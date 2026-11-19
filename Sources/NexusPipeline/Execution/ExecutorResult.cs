using NexusPipeline.Commands;
using NexusPipeline.Utils;

namespace NexusPipeline.Execution
{
	public class ExecutorResult
	{
		public readonly Status Status;
		public readonly int ExitCode;
		public readonly IReadOnlyCollection<string> Messages;
		public readonly IReadOnlyCollection<string> Files;
		public readonly CommandResult? Result;

		public ExecutorResult(Status status, int exitCode, IReadOnlyCollection<string> messages, IReadOnlyCollection<string> files, CommandResult? result = null)
		{
			Status = status;
			ExitCode = exitCode;
			Messages = messages;
			Files = files;
			Result = result;
		}
	};

	public class ExecutorResult<T> : ExecutorResult where T : CommandResult
	{
		public new T? Result => base.Result != null ? (T)base.Result : null;

		public ExecutorResult(ExecutorResult result)
			: base(result.Status, result.ExitCode, result.Messages, result.Files, result.Result)
		{
		}
	}

	public class ExecutorResults : ExecutorResult
	{
		public new Dictionary<string, string> Result { get; }

		public ExecutorResults(ExecutorResult result, Dictionary<string, string> results)
			: base(result.Status, result.ExitCode, result.Messages, result.Files, result.Result)
		{
			Result = results;
		}
	}
}
