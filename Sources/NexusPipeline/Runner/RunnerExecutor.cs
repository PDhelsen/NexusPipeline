using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Runner
{
	public interface IRunner
	{
		public event Action<string, string, RunnerState> OnExecute;

		public bool IsRunning { get; }
		public string Running { get; }
		public string Current { get; }

		public Task<RunnerResult<TResult>> Execute<TCommand, TResult, TArgs>(TArgs? args = null, CancellationToken token = default)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs;

		public Task<RunnerResults> Execute(string cmdline, CancellationToken cancellable = default);
	}

	public sealed class RunnerExecutor : IRunner
	{
		public event Action<string, string, RunnerState>? OnExecute;

		private ConfigurationsRegistry Configurations
		{
			get => field ?? throw new FlowException("Runner is not initialized");
			set => field = value;
		}
		private ServicesRegistry Services
		{
			get => field ?? throw new FlowException("Runner is not initialized");
			set => field = value;
		}
		private CommandsRegistry Commands
		{
			get => field ?? throw new FlowException("Runner is not initialized");
			set => field = value;
		}
		public IInput Input
		{
			get => field ?? throw new FlowException("Runner is not initialized");
			set => field = value;
		}

		public bool IsRunning => _running.Count > 0;
		public string Running => IsRunning ? _running.First() : string.Empty;
		public string Current => IsRunning ? _running.Last() : string.Empty;
		private List<string> _running = new();

		internal void Initialize(Pipeline pipeline)
		{
			Configurations = pipeline.Configurations;
			Services = pipeline.Services;
			Commands = pipeline.Commands;
			Input = Services.GetService<IInput>();
		}

		internal void Shutdown()
		{
			Configurations = null!;
			Services = null!;
			Commands = null!;
			Input = null!;
		}

		public async Task<RunnerResult<TResult>> Execute<TCommand, TResult, TArgs>(TArgs? args = null, CancellationToken cancellable = default)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs
		{
			CommandDescriptor? descriptor = Commands.GetDescriptor(Reflection.GetCommandlet<TCommand>());

			RunnerResult result = await Execute(descriptor, args, cancellable);

			return new RunnerResult<TResult>(result);
		}

		public async Task<RunnerResults> Execute(string cmdline, CancellationToken cancellable = default)
		{
			string[] tokens = Parser.Split(cmdline);
			string commandlet = Parser.ExtractCommandlet(tokens);
			CommandDescriptor? descriptor = Commands.GetDescriptor(commandlet);
			Dictionary<string, object?>? values = Parser.ParseCommand(descriptor, tokens);
			CommandArgs? arguments = Parser.ParseArguments(descriptor, values);

			RunnerResult result = await Execute(descriptor, arguments, cancellable);

			Dictionary<string, string> outputs = Parser.ParseResult(descriptor, result.Result);
			return new RunnerResults(result, outputs);
		}

		private async Task<RunnerResult> Execute(CommandDescriptor? descriptor, CommandArgs? args = null, CancellationToken cancellable = default)
		{
			bool createCancellable = cancellable == default;
			if (createCancellable)
			{
				cancellable = Input.CreateCancellable();
			}

			RunnerContext context = new RunnerContext(Configurations, cancellable);
			CommandResult? result = null;
			Command? command = null;

			if (!IsRunning)
			{
				OnExecute?.Invoke(Running, Current, RunnerState.BeforeRunning);
			}

			int runningMarker = _running.Count;

			try
			{
				context.CheckCancellable();
				if (descriptor == null || !descriptor.IsValid())
				{
					throw new CommandException("Skip execution because an invalid command was requested");
				}

				_running.Add(descriptor.Commandlet);
				OnExecute?.Invoke(Running, Current, RunnerState.StartRunning);

				command = (Command)Services.Create(descriptor.Command);
				result = await command.Execute(context, args);

				OnExecute?.Invoke(Running, Current, RunnerState.StopRunning);
				_running.RemoveAt(_running.Count - 1);

				context.UpdateStatus(result.Status);
			}
			catch (CommandException exception)
			{
				context.UpdateStatus(Status.NotStarted);
				context.RecordMessage(exception.ToMessage());
			}
			catch (QuitException exception)
			{
				context.UpdateStatus(Status.Quitted, exception.ExitCode);
				context.RecordMessage(exception.ToMessage());
			}
			catch (OperationCanceledException exception)
			{
				context.UpdateStatus(Status.Cancelled);
				context.RecordMessage(exception.ToMessage());
			}
			catch (Exception exception)
			{
				context.UpdateStatus(Status.Failed);
				context.RecordMessage(exception.ToMessage());
			}

			if (_running.Count > runningMarker)
			{
				int count = _running.Count - runningMarker;
				_running.RemoveRange(_running.Count - count, count);
			}

			if (!IsRunning)
			{
				OnExecute?.Invoke(Running, Current, RunnerState.AfterRunning);
			}

			if (createCancellable)
			{
				Input.ReleaseCancellable();
			}

			return context.BuildResult(result);
		}
	}
}
