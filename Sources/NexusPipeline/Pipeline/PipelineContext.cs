using NexusPipeline.Commands;
using NexusPipeline.Utils;
using System.Text;

namespace NexusPipeline.Pipeline
{
	public readonly record struct PipelineResult(
		Status Status,
		int ExitCode,
		string Message,
		IReadOnlyCollection<string> Files,
		CommandResult? Result
	);

	public class PipelineContext
	{
		private Status _status;
		private int _exitCode;
		private CancellationToken _token;
		private StringBuilder _messages;
		private List<string> _files;

		public CancellationToken Token => _token;

		public PipelineContext(CancellationToken token)
		{
			_status = Status.NotStarted;
			_exitCode = Constants.ExitCodeSuccess;
			_token = token;
			_messages = new StringBuilder();
			_files = new List<string>();
		}

		internal PipelineResult BuildResult(CommandResult? result = null)
		{
			return new PipelineResult(_status, _exitCode, _messages.ToString(), _files, result);
		}

		internal void UpdateStatus(Status status, int? exitCode = null)
		{
			if (!_status.TryUpdateStatus(status, out _status))
			{
				return;
			}

			_exitCode = exitCode != null ? exitCode.Value : _status.GetRelatedExitCode();
		}

		public void Quit(int exitCode = Constants.ExitCodeSuccess, string? message = "Pipeline has been requested to quit.")
		{
			throw new QuitException(exitCode, message);
		}

		public void CheckCancellation()
		{
			_token.ThrowIfCancellationRequested();
		}

		public void RecordMessage(string message)
		{
			_messages.AppendLine(message);
		}

		public void RecordFile(string path)
		{
			_files.Add(path);
		}

		public void RecordFolder(string path)
		{
			var paths = Directory.GetFiles(path);
			_files.AddRange(paths);
		}
	}
}
