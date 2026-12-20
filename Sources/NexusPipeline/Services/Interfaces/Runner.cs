using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Services
{
	public interface IRunner
	{
		public event Action<ExecutorState, CommandDescriptor?> OnRun;
		public event Action<ExecutorState, CommandDescriptor?> OnExecute;

		public bool IsRunning { get; }
		public string RunningTopLevel { get; }
		public string RunningBottomLevel { get; }
		public IReadOnlyList<CommandDescriptor?> Running { get; }

		public Task<ExecutorResult> Run(string cmdline);
		public void Cancel();
	}

	[Service(ServiceLifetime.Singleton, typeof(IRunner))]
	public class Runner : IRunner, IDisposable
	{
		public event Action<ExecutorState, CommandDescriptor?>? OnRun;
		public event Action<ExecutorState, CommandDescriptor?>? OnExecute;

		public bool IsRunning => _running.Count > 0;
		public string RunningTopLevel => _running.First()?.Commandlet ?? string.Empty;
		public string RunningBottomLevel => _running.Last()?.Commandlet ?? string.Empty;
		public IReadOnlyList<CommandDescriptor?> Running => _running;

		private List<CommandDescriptor?> _running = new List<CommandDescriptor?>();
		private CancellationTokenSource? _cancel = null;

		protected readonly IExecutor _executor;
		protected readonly ICommands _commands;
		protected readonly ILogger _logger;

		public Runner(IExecutor executor, ICommands commands, ILogger logger)
		{	
			_executor = executor;
			_commands = commands;
			_logger = logger;

			_executor.OnExecute += OnExecuted;
		}

		public void Dispose()
		{
			_executor.OnExecute -= OnExecuted;
		}

		protected virtual void OnExecuted(ExecutorState state, CommandDescriptor? descriptor)
		{
			UpdateRunningStatus(state, descriptor);
			OnExecute?.Invoke(state, descriptor);
		}

		public virtual async Task<ExecutorResult> Run(string cmdline)
		{
			if (IsRunning)
			{
				throw new FlowException("Runner is already running");
			}

			string[] tokens = Parser.Split(cmdline);
			string commandlet = Parser.ExtractCommandlet(tokens);
			CommandDescriptor? descriptor = _commands.GetDescriptor(commandlet);

			_cancel = new CancellationTokenSource();
			OnRun?.Invoke(ExecutorState.BeforeExecuting, descriptor);

			var result = await _executor.Execute(cmdline, _cancel.Token, CreateToken());
			LogResult(Parser.ExtractCommandlet(tokens), Parser.ExtractArgs(tokens), result, result.Parsed);

			OnRun?.Invoke(ExecutorState.AfterExecuting, descriptor);
			_cancel.Dispose();
			_cancel = null;

			return result;
		}

		public void Cancel()
		{
			if (_cancel == null)
			{
				throw new FlowException("Runner is not running");
			}

			_cancel?.Cancel();
		}

		protected virtual void LogResult(string commandlet, Dictionary<string, string> inputs, ExecutorResult result, IReadOnlyDictionary<string, string> outputs)
		{
			_logger.Log($"Executed: {commandlet} exited with {result.Status} (ExitCode: {result.ExitCode})", ILogger.ToLogLevel(result.Status, result.ExitCode));

			if (inputs.Count > 0)
			{
				_logger.Important("Inputs:");
				foreach (var (field, value) in inputs)
				{
					_logger.Info($"{field}: {value}");
				}
			}
			if (outputs.Count > 0)
			{
				_logger.Important("Output:");
				foreach (var (field, value) in outputs)
				{
					_logger.Info($"{field}: {value}");
				}
			}
			if (result.Messages.Count > 0)
			{
				_logger.Important("Messages:");
				foreach (var message in result.Messages)
				{
					_logger.Info(message);
				}
			}
			if (result.Files.Count > 0)
			{
				_logger.Important("Files:");
				foreach (var file in result.Files)
				{
					_logger.Info(file);
				}
			}

			_logger.Log(string.Empty, LogLevel.Info, false);
		}

		protected virtual void UpdateRunningStatus(ExecutorState state, CommandDescriptor? descriptor)
		{
			if (state == ExecutorState.BeforeExecuting)
			{
				_running.Add(descriptor);
			}
			else if (state == ExecutorState.AfterExecuting)
			{
				_running.RemoveAt(Running.Count - 1);
			}
		}

		protected ExecutorToken CreateToken()
		{
			return ExecutorToken.Create();
		}
	}
}
