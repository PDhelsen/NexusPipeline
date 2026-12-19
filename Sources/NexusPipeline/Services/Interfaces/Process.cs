using NexusPipeline.Configuration;
using NexusPipeline.Misc;
using System.Diagnostics;
using System.Text;
using ProcessHandle = System.Diagnostics.Process;

namespace NexusPipeline.Services
{
	public record ProcessInfo
	{
		public string Command = string.Empty;
		public string Arguments = string.Empty;
		public string WorkingDir = string.Empty;
		public string Environment = string.Empty;
		public bool NoWindow = true;
		public bool Wait = true;

		public bool RedirectOutput = true;
		public bool Accumulate = false;
		public Action<string, bool>? OnOutput = null;
	}

	public record ProcessResult
	{
		public int ExitCode = 0;
		public string Output = string.Empty;
	}

	public interface IProcess
	{
		public Task<ProcessResult> Execute(ProcessInfo info, IConfigurationProject? project, CancellationToken cancel = default);
	}

	public abstract class Process : IProcess
	{
		public const string EnvironmentPipeline = "NEXUS_PIPELINE";
		public const string EnvironmentFramework = "NEXUS_FRAMEWORK";
		public const string EnvironmentEngine = "NEXUS_ENGINE";
		public const string EnvironmentProject = "NEXUS_PROJECT";

		protected readonly ILogger _logger;
		protected readonly IConfigurations _configurations;
		protected readonly IInput _input;

		public Process(ILogger logger, IConfigurations configurations, IInput input)
		{
			_logger = logger;
			_configurations = configurations;
			_input = input;
		}

		public async Task<ProcessResult> Execute(ProcessInfo info, IConfigurationProject? project, CancellationToken cancellable = default)
		{
			ProcessStartInfo start = CreateStartInfo(info, project);

			using ProcessHandle handle = new ProcessHandle();
			handle.StartInfo = start;

			bool hasStarted = false;
			string exception = string.Empty;
			try
			{
				hasStarted = handle.Start();
			}
			catch (Exception ex)
			{
				exception = ex.Message;
			}
			if (!hasStarted || !string.IsNullOrEmpty(exception))
			{
				return new ProcessResult
				{
					ExitCode = ExitCode.Error,
					Output = string.Empty
				};
			}

			_logger.Info($"Process {start.FileName} is starting (Wait = {info.Wait}) with arguments: {start.Arguments}");
			if (!info.Wait)
			{
				return new ProcessResult
				{
					ExitCode = ExitCode.Success,
					Output = string.Empty
				};
			}

			StringBuilder? builder = start.RedirectStandardOutput && info.Accumulate ? new StringBuilder() : null;
			if (start.RedirectStandardOutput)
			{
				handle.OutputDataReceived += (_, e) => HandleOutput(e.Data, false, builder, info.OnOutput);
				handle.ErrorDataReceived += (_, e) => HandleOutput(e.Data, true, builder, info.OnOutput);

				handle.BeginOutputReadLine();
				handle.BeginErrorReadLine();
			}

			bool createCancellable = cancellable == default;
			if (createCancellable)
			{
				cancellable = _input.CreateCancellable();
			}

			await handle.WaitForExitAsync(cancellable);
			handle.WaitForExit(); // Make sure all output has been consumed

			if (createCancellable)
			{
				_input.ReleaseCancellable();
			}

			return new ProcessResult
			{
				ExitCode = handle.ExitCode,
				Output = builder?.ToString() ?? string.Empty
			};
		}

		protected virtual ProcessStartInfo CreateStartInfo(ProcessInfo info, IConfigurationProject? project)
		{
			var environments = Parser.ParseCommandArgDict(info.Environment);
			environments.TryAdd(EnvironmentPipeline, _configurations.Pipeline.Root);
			environments.TryAdd(EnvironmentFramework, Path.Combine(_configurations.Pipeline.Installs, "NexusFramework"));
			environments.TryAdd(EnvironmentEngine, Path.Combine(_configurations.Pipeline.Installs, "NexusEngine"));
			environments.TryAdd(EnvironmentProject, project?.Root ?? string.Empty);
			var workingDir = !string.IsNullOrEmpty(info.WorkingDir) ? info.WorkingDir : project?.Root ?? Paths.InstallDirectory;
			var arguments = !string.IsNullOrEmpty(info.Arguments) ? info.Arguments : string.Empty;
			foreach (var (key, value) in environments)
			{
				arguments = arguments.Replace(key, value);
			}
			var redirect = info.RedirectOutput && info.Wait;

			ProcessStartInfo start = new ProcessStartInfo();
			start.FileName = info.Command;
			start.Arguments = arguments;
			start.WorkingDirectory = workingDir;
			start.CreateNoWindow = info.NoWindow;
			start.UseShellExecute = false;
			start.RedirectStandardOutput = redirect;
			start.RedirectStandardError = redirect;
			foreach (var (env, value) in environments)
			{
				start.Environment[env] = value;
			}

			return start;
		}

		private void HandleOutput(string? message, bool error, StringBuilder? output, Action<string, bool>? callback)
		{
			if (string.IsNullOrEmpty(message))
			{
				return;
			}

			if (output != null)
			{
				lock (output)
				{
					output.AppendLine(message);
				}
			}

			if (callback != null)
			{
				callback.Invoke(message, error);
			}

			_logger.Log(message, error ? LogLevel.Exception : LogLevel.Info);
		}
	}
}
