using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Services.Common
{
	public interface IRunner
	{
		public event Action<ExecutorState, CommandDescriptor?> OnRun;
		public event Action<ExecutorState, CommandDescriptor?> OnExecute;

		public bool IsRunning { get; }
		public string RunningTopLevel { get; }
		public string RunningBottomLevel { get; }
		public IReadOnlyList<CommandDescriptor?> Running { get; }

		public Task<ExecutorResult<TResult>> Run<TCommand, TResult, TArgs>(TArgs? args = null, CancellationToken cancellable = default)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs;

		public Task<ExecutorResults> Run(string cmdline, CancellationToken cancellable = default);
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

		protected readonly IExecutor _executor;
		protected readonly ICommands _commands;
		protected readonly ILogger _logger;
		protected readonly IInput _input;

		public Runner(IExecutor executor, ICommands commands, ILogger logger, IInput input)
		{	
			_executor = executor;
			_commands = commands;
			_logger = logger;
			_input = input;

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

		public virtual async Task<ExecutorResult<TResult>> Run<TCommand, TResult, TArgs>(TArgs? args = null, CancellationToken cancellable = default)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs
		{
			if (IsRunning)
			{
				throw new FlowException("Runner is already running");
			}

			string commandlet = Reflection.GetCommandlet<TCommand>();
			CommandDescriptor? descriptor = _commands.GetDescriptor(Reflection.GetCommandlet<TCommand>());

			OnRun?.Invoke(ExecutorState.BeforeExecuting, descriptor);

			bool createCancellable = cancellable == default;
			if (createCancellable)
			{
				cancellable = _input.CreateCancellable();
			}

			var result = await _executor.Execute<TCommand, TResult, TArgs>(args, cancellable, CreateToken());

			LogResult(commandlet, Parser.ParseArguments(args), result, Parser.ParseResult(result.Result));

			if (createCancellable)
			{
				_input.ReleaseCancellable();
			}

			OnRun?.Invoke(ExecutorState.AfterExecuting, descriptor);

			return result;
		}

		public virtual async Task<ExecutorResults> Run(string cmdline, CancellationToken cancellable = default)
		{
			if (IsRunning)
			{
				throw new FlowException("Runner is already running");
			}

			string[] tokens = Parser.Split(cmdline);
			string commandlet = Parser.ExtractCommandlet(tokens);
			CommandDescriptor? descriptor = _commands.GetDescriptor(commandlet);

			OnRun?.Invoke(ExecutorState.BeforeExecuting, descriptor);

			bool createCancellable = cancellable == default;
			if (createCancellable)
			{
				cancellable = _input.CreateCancellable();
			}

			var result = await _executor.Execute(cmdline, cancellable, CreateToken());

			LogResult(Parser.ExtractCommandlet(tokens), Parser.ExtractArgs(tokens), result, result.Result);

			if (createCancellable)
			{
				_input.ReleaseCancellable();
			}

			OnRun?.Invoke(ExecutorState.AfterExecuting, descriptor);

			return result;
		}

		protected virtual void LogResult(string commandlet, Dictionary<string, string> inputs, ExecutorResult result, Dictionary<string, string> outputs)
		{
			_logger.Log($"Executed: {commandlet} exited with {result.Status} (ExitCode: {result.ExitCode})", result.Status.ToLogLevel(result.ExitCode));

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
