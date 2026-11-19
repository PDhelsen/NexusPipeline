using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Utils;

namespace NexusPipeline.Execution
{
	public enum ExecutionState
	{
		BeforeExecuting, StartExecuting, StopExecuting, AfterExecuting
	}

	public sealed class ExecutorContext
	{
		private Status _status;
		private int _exitCode;
		private CancellationToken _cancellable;
		private List<string> _messages;
		private List<string> _files;

		public IConfigurationPipeline Pipeline { get; }
		public IConfigurationUser User { get; }
		public IConfigurationProject? Project { get; }
		public Paths Paths { get; }

		internal ExecutorContext(IConfigurations configs, CancellationToken token)
		{
			_status = Status.NotStarted;
			_exitCode = ExitCode.Success;
			_cancellable = token;
			_messages = new List<string>();
			_files = new List<string>();

			Pipeline = configs.Pipeline;
			User = configs.User;
			Project = configs.Project;
			Paths = new Paths(Project?.Root ?? string.Empty, true);
		}

		internal ExecutorResult BuildResult(CommandResult? result = null)
		{
			Paths.Dispose();
			return new ExecutorResult(_status, _exitCode, _messages, _files, result);
		}

		internal void UpdateStatus(Status status, int? exitCode = null)
		{
			if (!_status.TryUpdateStatus(status, out _status))
			{
				return;
			}

			_exitCode = exitCode != null ? exitCode.Value : _status.GetRelatedExitCode();
		}

		public void Quit(int exitCode = ExitCode.Success, string? message = QuitException.DefaultMessage)
		{
			throw new QuitException(exitCode, message);
		}

		public void CheckCancellable()
		{
			_cancellable.ThrowIfCancellationRequested();
		}

		public CancellationToken GetCancellable()
		{
			return _cancellable;
		}

		public void RecordMessage(string message)
		{
			message = message.TrimEnd('\r', '\n');
			_messages.Add(message);
		}

		public void RecordMessages(IEnumerable<string> messages)
		{
			foreach (var message in messages)
			{
				RecordFile(message);
			}
		}

		public void RecordFile(string path)
		{
			_files.Add(path);
		}

		public void RecordFiles(IEnumerable<string> paths)
		{
			_files.AddRange(paths);
		}

		public void RecordFolder(string path)
		{
			RecordFiles(Directory.GetFiles(path));
		}
	}
}
