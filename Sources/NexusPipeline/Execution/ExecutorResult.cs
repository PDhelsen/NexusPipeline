using NexusPipeline.Commands;
using NexusPipeline.Misc;

namespace NexusPipeline.Execution
{
	public class ExecutorResult
	{
		public Status Status { get; }
		public int ExitCode { get; }
		public IReadOnlyCollection<string> Messages { get; }
		public IReadOnlyCollection<string> Files { get; }
		public CommandResult? Result { get; }
		public IReadOnlyDictionary<string, string> Parsed => _parsed;

		private readonly Dictionary<string, string> _parsed = new();

		public ExecutorResult(Status status, int exitCode, IReadOnlyCollection<string> messages, IReadOnlyCollection<string> files, CommandResult? result = null)
		{
			Status = status;
			ExitCode = exitCode;
			Messages = messages;
			Files = files;
			Result = result;
		}

		internal void SetParsedResult(Dictionary<string, string> results)
		{
			foreach (var (key, value) in results)
			{
				_parsed[key] = value;
			}
		}
	};
}
