using NexusPipeline.Commands;
using NexusPipeline.Utils;

namespace NexusPipeline.Runner
{
	public class RunnerResult
	{
		public readonly Status Status;
		public readonly int ExitCode;
		public readonly IReadOnlyCollection<string> Messages;
		public readonly IReadOnlyCollection<string> Files;
		public readonly CommandResult? Result;

		public RunnerResult(Status status, int exitCode, IReadOnlyCollection<string> messages, IReadOnlyCollection<string> files, CommandResult? result = null)
		{
			Status = status;
			ExitCode = exitCode;
			Messages = messages;
			Files = files;
			Result = result;
		}
	};

	public class RunnerResult<T> : RunnerResult where T : CommandResult
	{
		public new T? Result => base.Result != null ? (T)base.Result : null;

		public RunnerResult(RunnerResult result)
			: base(result.Status, result.ExitCode, result.Messages, result.Files, result.Result)
		{
		}
	}

	public class RunnerResults : RunnerResult
	{
		public new Dictionary<string, string> Result { get; }

		public RunnerResults(RunnerResult result, Dictionary<string, string> results)
			: base(result.Status, result.ExitCode, result.Messages, result.Files, result.Result)
		{
			Result = results;
		}
	}
}
