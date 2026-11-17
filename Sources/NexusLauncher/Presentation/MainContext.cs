using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusLauncher.Presentation
{
	public class MainContext : ObservableObject
	{
		public RunnerContext Runner { get; }
		public CommandContext Commands { get; }

        public MainContext(RunnerContext runner, CommandContext commands)
		{
			Runner = runner;
			Commands = commands;
		}
	}
}
