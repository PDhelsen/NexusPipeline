using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Misc;

namespace NexusPipeline.Execution
{
	public enum ExecutorState
	{
		BeforeExecuting, StartExecuting, StopExecuting, AfterExecuting
	}

	public readonly struct ExecutorToken
	{
		public readonly Guid Id;

		internal static ExecutorToken Create()
		{
			return new ExecutorToken(Guid.NewGuid());
		}

		private ExecutorToken(Guid id)
		{
			Id = id;
		}
	}

	public sealed class ExecutorContext
	{
		private ExecutorToken _executionToken;
		private Status _status;
		private int _exitCode;
		private CancellationToken _cancelToken;
		private List<string> _messages;
		private List<string> _files;

		public IConfigurationPipeline Pipeline { get; }
		public IConfigurationUser User { get; }
		public IConfigurationProject? Project { get; }
		public Paths Paths { get; }

		internal ExecutorContext(IConfigurations configs, CancellationToken cancelToken, ExecutorToken executionToken)
		{
			_executionToken = executionToken;
			_status = Status.NotStarted;
			_exitCode = ExitCode.Success;
			_cancelToken = cancelToken;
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

		public void CheckCancelToken()
		{
			_cancelToken.ThrowIfCancellationRequested();
		}

		public CancellationToken GetCancelToken()
		{
			return _cancelToken;
		}

		public ExecutorToken GetExecutionToken()
		{
			return _executionToken;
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
				RecordMessage(message);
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
