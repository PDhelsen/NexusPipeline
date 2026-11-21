using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusLauncher.Presentation
{
	public class MainContext : ObservableObject
	{
		public RunnerContext Runner { get; }
		public CommandContext Commands { get; }
		public ConfigurationContext Configurations { get; }

		public MainContext(RunnerContext runner, CommandContext commands, ConfigurationContext configurations)
		{
			Runner = runner;
			Commands = commands;
			Configurations = configurations;
		}
	}
}
