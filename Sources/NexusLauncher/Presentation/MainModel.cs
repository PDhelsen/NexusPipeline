using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusLauncher.Presentation
{
	public class MainModel : ObservableObject
	{
		public RunnerModel Runner { get; }
		public CommandModel Commands { get; }
		public ConfigurationModel Configurations { get; }

		public MainModel(RunnerModel runner, CommandModel commands, ConfigurationModel configurations)
		{
			Runner = runner;
			Commands = commands;
			Configurations = configurations;
		}
	}
}
