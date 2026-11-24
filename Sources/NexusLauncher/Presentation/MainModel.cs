using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusLauncher.Presentation
{
	public class MainModel : ObservableObject
	{
		public RunnerModel Runner { get; }
		public CommandModel Commands { get; }
		public ProjectsModel Projects { get; }

		public MainModel(RunnerModel runner, CommandModel commands, ProjectsModel projects)
		{
			Runner = runner;
			Commands = commands;
			Projects = projects;
		}
	}
}
