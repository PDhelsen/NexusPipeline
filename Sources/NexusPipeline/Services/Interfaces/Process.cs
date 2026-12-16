using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.Diagnostics;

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
		public bool RedirectOutput = true;
		public bool Wait = true;
	}

	public interface IProcess
	{
		public Task<int> Execute(ProcessInfo info, ExecutorContext context);
	}

	public abstract class Process : IProcess
	{
		public const string EnvironmentPipeline = "NEXUS_PIPELINE";
		public const string EnvironmentFramework = "NEXUS_FRAMEWORK";
		public const string EnvironmentEngine = "NEXUS_ENGINE";
		public const string EnvironmentProject = "NEXUS_PROJECT";

		protected readonly ILogger _logger;

		public Process(ILogger logger)
		{
			_logger = logger;
		}

		public async Task<int> Execute(ProcessInfo info, ExecutorContext context)
		{
			ProcessStartInfo start = CreateStartInfo(info, context);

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
				context.RecordMessage("Process failed to start");
				context.RecordMessage(exception);
				return ExitCode.Error;
			}

			_logger.Info($"Process {start.FileName} is starting (Wait = {info.Wait}) with arguments: {start.Arguments}");
			if (!info.Wait)
			{
				return ExitCode.Success;
			}

			if (start.RedirectStandardOutput)
			{
				handle.OutputDataReceived += (_, e) => _logger.Info(e.Data);
				handle.ErrorDataReceived += (_, e) => _logger.Error(e.Data);

				handle.BeginOutputReadLine();
				handle.BeginErrorReadLine();
			}

			await handle.WaitForExitAsync(context.GetCancellable());

			return handle.ExitCode;
		}

		protected virtual ProcessStartInfo CreateStartInfo(ProcessInfo info, ExecutorContext context)
		{
			var environments = Parser.ParseCommandArgDict(info.Environment);
			environments.TryAdd(EnvironmentPipeline, context.Pipeline.Root);
			environments.TryAdd(EnvironmentFramework, Path.Combine(context.Pipeline.Installs, "NexusFramework"));
			environments.TryAdd(EnvironmentEngine, Path.Combine(context.Pipeline.Installs, "NexusEngine"));
			environments.TryAdd(EnvironmentProject, context.Project?.Root ?? string.Empty);
			var workingDir = !string.IsNullOrEmpty(info.WorkingDir) ? info.WorkingDir :
				context.Project != null ? context.Project.Root :
				Paths.InstallDirectory;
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
	}
}
