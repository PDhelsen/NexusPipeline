using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Services;
using NexusPipeline.Misc;
using System.Reflection;

namespace NexusPipeline
{
	public sealed class Pipeline : IDisposable
	{
		public ConfigurationsRegistry Configurations { get; } = new ConfigurationsRegistry();
		public ServicesRegistry Services { get; } = new ServicesRegistry();
		public CommandsRegistry Commands { get; } = new CommandsRegistry();
		public Executor Executor { get; } = new Executor();

		public void Create()
		{
			Configurations.Initialize();
			Configurations.Load(Configurations.Paths.Root);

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

			Services.AddService<IConfigurations>(Configurations);
			Services.AddService<IServices>(Services);
			Services.AddService<ICommands>(Commands);
			Services.AddService<IExecutor>(Executor);

			Services.Initialize();
			Commands.Initialize(this);
			Executor.Initialize(this);

			Configurations.OnProjectChanged += Commands.AddCommands;
			Configurations.SetActiveProject(Configurations.User.Active, true);
		}

		public void Dispose()
		{
			Configurations.Save();

			Configurations.SetActiveProject(string.Empty, true);
			Configurations.OnProjectChanged -= Commands.AddCommands;

			Executor.Shutdown();
			Commands.Shutdown();
			Services.Shutdown();
			Configurations.Shutdown();
		}
	}
}
