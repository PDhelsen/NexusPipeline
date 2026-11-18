using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Runner;
using NexusPipeline.Services;
using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline
{
	public sealed class Pipeline : IDisposable
	{
		public ConfigurationsRegistry Configurations { get; } = new ConfigurationsRegistry();
		public ServicesRegistry Services { get; } = new ServicesRegistry();
		public CommandsRegistry Commands { get; } = new CommandsRegistry();
		public RunnerExecutor Runner { get; } = new RunnerExecutor();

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

			Services.AddService<IConfigurations>(Configurations);
			Services.AddService<IServices>(Services);
			Services.AddService<ICommands>(Commands);
			Services.AddService<IRunner>(Runner);
			Services.Initialize();

			Configurations.OnProjectChanged += Commands.AddCommands;
			Configurations.SetActiveProject(Configurations.User.Active, true);

			Runner.Initialize(this);
		}

		public void Dispose()
		{
			Configurations.OnProjectChanged -= Commands.AddCommands;

			Runner.Shutdown();
			Commands.Shutdown();
			Services.Shutdown();
			Configurations.Shutdown();
		}
	}
}
