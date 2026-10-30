using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Utils;
using System.Text;

namespace NexusPipeline.Pipeline
{
	public class PipelineContext
	{
		private Status _status;
		private int _exitCode;
		private StringBuilder _messages;
		private List<string> _files;

		public ConfigurationPipeline Pipeline { get; }
		public ConfigurationProject? Project { get; }
		public Paths Paths { get; }
		public CancellationToken Token { get; }

		public PipelineContext(ConfigurationPipeline pipeline, ConfigurationProject? project, CancellationToken token)
		{
			_status = Status.NotStarted;
			_exitCode = Constants.ExitCodeSuccess;
			_messages = new StringBuilder();
			_files = new List<string>();

			Pipeline = pipeline;
			Project = project;
			Paths = new Paths(project?.Root ?? string.Empty);
			Token = token;
		}

		internal PipelineResult BuildResult(CommandResult? result = null)
		{
			Paths.Dispose();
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
			Token.ThrowIfCancellationRequested();
		}

		public void RecordMessage(string message)
		{
			message = message.TrimEnd('\r', '\n');
			_messages.AppendLine(message);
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
