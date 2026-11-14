using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusLauncher.Presentation
{
	public class MainContext : ObservableObject
	{
		public RunnerContext Runner { get; }

		public MainContext(RunnerContext runner)
		{
			Runner = runner;
		}
	}
}
