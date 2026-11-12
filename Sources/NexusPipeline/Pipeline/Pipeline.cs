using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Pipeline
{
	public interface IPipeline
	{
		public Command? Current { get; }
		public bool IsRunning { get; }

		public Task<PipelineResult<TResult>> Execute<TCommand, TResult, TArgs>(TArgs? args = null, CancellationToken cancellable = default)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs;

		public Task<PipelineResult> Execute(string commandlet, CommandArgs? args = null, CancellationToken cancellable = default);
	}

	public sealed class Pipeline : IPipeline, IDisposable
	{
		public ConfigurationsRegistry Configurations { get; } = new ConfigurationsRegistry();
		public ServicesRegistry Services { get; } = new ServicesRegistry();
		public CommandsRegistry Commands { get; } = new CommandsRegistry();

		public Command? Current { get; private set; } = null;
		public bool IsRunning => Current != null;

		public void Run()
		{
			Configurations.Initialize(Paths.WorkingDirectory);

			var assemblies = new Assembly?[]
			{
				Assembly.GetExecutingAssembly(),
				Assembly.GetEntryAssembly(),
				Reflection.LoadAssembly(Configurations.Pipeline.Dll)
			};

			foreach (var assembly in assemblies)
			{
				if (assembly == null)
				{
					continue;
				}

				Services.AddServices(assembly);
				Commands.AddCommands(assembly);
			}

			Services.AddService<IPipeline>(this);
			Services.AddService<IConfiguration>(Configurations);
			Services.AddService<IServices>(Services);
			Services.AddService<ICommands>(Commands);
			Services.Initialize();

			Configurations.OnProjectChanged += Commands.AddCommands;
			Configurations.SetActiveProject(Configurations.User.Active, true);
		}

		public void Dispose()
		{
			Configurations.OnProjectChanged -= Commands.AddCommands;

			Commands.Shutdown();
			Services.Shutdown();
			Configurations.Shutdown();
		}

		public async Task<PipelineResult<TResult>> Execute<TCommand, TResult, TArgs>(TArgs? args = null, CancellationToken token = default)
			where TCommand : Command<TResult, TArgs>
			where TResult : CommandResult
			where TArgs : CommandArgs
		{
			var result = await Execute(typeof(TCommand), args, token).ConfigureAwait(false);
			return new PipelineResult<TResult>(result);
		}

		public async Task<PipelineResult> Execute(string commandlet, CommandArgs? args = null, CancellationToken cancellable = default)
		{
			CommandDescriptor descriptor = Commands.GetDescriptor(commandlet);
			if (args != null && args.GetType() != descriptor.Arguments)
			{
				throw new CommandException($"Invalid command dispatch {commandlet}. The provided args doesn't match the expected type.");
			}

			return await Execute(descriptor.Command, args, cancellable).ConfigureAwait(false);
		}

		private async Task<PipelineResult> Execute(Type type, CommandArgs? args = null, CancellationToken cancellable = default)
		{
			PipelineContext context = new PipelineContext(Configurations, cancellable);
			CommandResult? result = null;

			try
			{
				context.CheckCancellable();
				if (type == null)
				{
					context.RecordMessage("Skip execution because no command were requested");
					return context.BuildResult();
				}

				Current = (Command)Services.Create(type);
				result = await Current.Execute(context, args);

				context.UpdateStatus(result.Status);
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

			Current = null;
			return context.BuildResult(result);
		}
	}
}
