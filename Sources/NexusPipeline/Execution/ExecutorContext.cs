using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Utils;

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
		private ExecutorToken _token;
		private Status _status;
		private int _exitCode;
		private CancellationToken _cancellable;
		private List<string> _messages;
		private List<string> _files;

		public IConfigurationPipeline Pipeline { get; }
		public IConfigurationUser User { get; }
		public IConfigurationProject? Project { get; }
		public Paths Paths { get; }

		internal ExecutorContext(IConfigurations configs, CancellationToken cancellable, ExecutorToken token)
		{
			_token = token;
			_status = Status.NotStarted;
			_exitCode = ExitCode.Success;
			_cancellable = cancellable;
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

		public ExecutorToken GetToken()
		{
			return _token;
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
