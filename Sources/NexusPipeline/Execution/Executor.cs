using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using NexusPipeline.Misc;

namespace NexusPipeline.Execution
{
	public interface IExecutor
	{
		public event Action<ExecutorState, CommandDescriptor?> OnExecute;

		public Task<ExecutorResult> Execute(string cmdline, CancellationToken cancelToken, ExecutorToken executionToken);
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

		public async Task<ExecutorResult> Execute(string cmdline, CancellationToken cancelToken, ExecutorToken executionToken)
		{
			string[] tokens = Parser.Split(cmdline);
			string commandlet = Parser.ExtractCommandlet(tokens);
			CommandDescriptor? descriptor = _commands.GetDescriptor(commandlet);
			Dictionary<string, object?> values = Parser.ParseCommand(descriptor, tokens);
			CommandArgs? arguments = Parser.ParseArguments(descriptor, values);

			ExecutorResult result = await Execute(descriptor, arguments, cancelToken, executionToken);

			Dictionary<string, string> outputs = Parser.ParseResult(descriptor, result.Result);
			result.SetParsedResult(outputs);

			return result;
		}

		private async Task<ExecutorResult> Execute(CommandDescriptor? descriptor, CommandArgs? args, CancellationToken cancelToken, ExecutorToken executionToken)
		{
			ExecutorContext context = new ExecutorContext(_configurations, cancelToken, executionToken);
			CommandResult? result = null;
			Command? command = null;

			OnExecute?.Invoke(ExecutorState.BeforeExecuting, descriptor);

			try
			{
				context.CheckCancelToken();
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
