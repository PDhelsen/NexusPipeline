using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;
using System.Diagnostics;

using ProcessHandle = System.Diagnostics.Process;

namespace NexusPipeline.Common.Process
{
	public class TerminalArgs : CommandArgs
	{
		[CommandArgument] public string Command { get; init; } = "";
		[CommandArgument] public string Arguments { get; init; } = "";
		[CommandArgument] public string WorkingDir { get; init; } = "";
		[CommandArgument] public string Environment { get; init; } = "";
		[CommandArgument] public bool NoWindow { get; init; } = true;
		[CommandArgument] public bool RedirectOutput { get; init; } = true;
		[CommandArgument] public bool Wait { get; init; } = true;
	}

	public class TerminalResult : CommandResult
	{
		[CommandResult] public int ExitCode { get; init; } = 0;
	}

	[Command("process.terminal")]
	public class Terminal : Command<TerminalResult, TerminalArgs>
	{
		private readonly ILogger _logger;

		public Terminal(ILogger logger)
		{
			_logger = logger;
		}

		protected override async Task<TerminalResult> Execute(ExecutorContext context, TerminalArgs? args)
		{
			if (args == null || string.IsNullOrWhiteSpace(args.Command))
			{
				context.RecordMessage("Invalid process arguments");
				return new TerminalResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var environments = Parser.ParseCommandArgDict(args.Environment);
			bool redirect = args.RedirectOutput && args.Wait;

			ProcessStartInfo info = new ProcessStartInfo();
			info.FileName = args.Command;
			info.Arguments = args.Arguments;
			info.WorkingDirectory =
				!string.IsNullOrEmpty(args.WorkingDir) ? args.WorkingDir :
				context.Project != null ? context.Project.Root :
				Paths.WorkingDirectory;
			info.CreateNoWindow = args.NoWindow;
			info.UseShellExecute = false;
			if (redirect)
			{
				info.RedirectStandardOutput = true;
				info.RedirectStandardError = true;
			}
			foreach (var (env, value) in environments)
			{
				info.Environment[env] = value;
			}
			foreach (var (env, value) in ProcessUtils.GetDefaultEnvironmentVars(context))
			{
				info.Environment.TryAdd(env, value);
			}

			using ProcessHandle handle = new ProcessHandle();
			handle.StartInfo = info;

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
				return new TerminalResult
				{
					Status = Status.Failed,
					ExitCode = ExitCode.Error
				};
			}

			_logger.Info($"Process {args.Command} is starting (Wait = {args.Wait}) with arguments: {args.Arguments}");
			if (!args.Wait)
			{
				return new TerminalResult
				{
					Status = Status.Succeeded,
					ExitCode = ExitCode.Success
				};
			}

			if (redirect)
			{
				handle.OutputDataReceived += (_, e) => _logger.Info(e.Data);
				handle.ErrorDataReceived += (_, e) => _logger.Error(e.Data);

				handle.BeginOutputReadLine();
				handle.BeginErrorReadLine();
			}

			await handle.WaitForExitAsync(context.GetCancellable());

			var exitCode = handle.ExitCode;
			var status = StatusExtension.GetRelatedStatus(exitCode);
			return new TerminalResult
			{
				Status = status,
				ExitCode = exitCode
			};
		}
	}
}
