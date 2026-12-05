using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using NexusPipeline.Utils;

namespace NexusPipeline.Execution
{
	public interface IExecutor
	{
		public event Action<ExecutorState, CommandDescriptor?> OnExecute;

		public Task<ExecutorResult<TResult>> Execute<TCommand, TResult, TArgs>(TArgs? args, CancellationToken cancellable, ExecutorToken token)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs;

		public Task<ExecutorResults> Execute(string cmdline, CancellationToken cancellable, ExecutorToken token);
	}

	public sealed class Executor : IExecutor
	{
		public event Action<ExecutorState, CommandDescriptor?>? OnExecute;

		private ConfigurationsRegistry _configurations
		{
			get => field ?? throw new FlowException("Executor is not initialized");
			set => field = value;
		}
		private ServicesRegistry _services
		{
			get => field ?? throw new FlowException("Executor is not initialized");
			set => field = value;
		}
		private CommandsRegistry _commands
		{
			get => field ?? throw new FlowException("Executor is not initialized");
			set => field = value;
		}

		internal void Initialize(Pipeline pipeline)
		{
			_configurations = pipeline.Configurations;
			_services = pipeline.Services;
			_commands = pipeline.Commands;
		}

		internal void Shutdown()
		{
			_configurations = null!;
			_services = null!;
			_commands = null!;
		}

		public async Task<ExecutorResult<TResult>> Execute<TCommand, TResult, TArgs>(TArgs? args, CancellationToken cancellable, ExecutorToken token)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs
		{
			CommandDescriptor? descriptor = _commands.GetDescriptor(Reflection.GetCommandlet<TCommand>());

			ExecutorResult result = await Execute(descriptor, args, cancellable, token);

			return new ExecutorResult<TResult>(result);
		}

		public async Task<ExecutorResults> Execute(string cmdline, CancellationToken cancellable, ExecutorToken token)
		{
			string[] tokens = Parser.Split(cmdline);
			string commandlet = Parser.ExtractCommandlet(tokens);
			CommandDescriptor? descriptor = _commands.GetDescriptor(commandlet);
			Dictionary<string, object?> values = Parser.ParseCommand(descriptor, tokens);
			CommandArgs? arguments = Parser.ParseArguments(descriptor, values);

			ExecutorResult result = await Execute(descriptor, arguments, cancellable, token);

			Dictionary<string, string> outputs = Parser.ParseResult(descriptor, result.Result);
			return new ExecutorResults(result, outputs);
		}

		private async Task<ExecutorResult> Execute(CommandDescriptor? descriptor, CommandArgs? args, CancellationToken cancellable, ExecutorToken token)
		{
			ExecutorContext context = new ExecutorContext(_configurations, cancellable, token);
			CommandResult? result = null;
			Command? command = null;

			OnExecute?.Invoke(ExecutorState.BeforeExecuting, descriptor);

			try
			{
				context.CheckCancellable();
				if (descriptor == null || !descriptor.IsValid())
				{
					throw new CommandException("Skip execution because an invalid command was requested");
				}

				OnExecute?.Invoke(ExecutorState.StartExecuting, descriptor);

				command = (Command)_services.Create(descriptor.Command);
				result = await command.Execute(context, args);

				OnExecute?.Invoke(ExecutorState.StopExecuting, descriptor);

				context.UpdateStatus(result.Status, result.ExitCode);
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

			OnExecute?.Invoke(ExecutorState.AfterExecuting, descriptor);

			return context.BuildResult(result);
		}
	}
}
