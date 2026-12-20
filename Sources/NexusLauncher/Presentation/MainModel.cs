using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusLauncher.Presentation
{
	public class MainModel : ObservableObject
	{
		public RunnerModel Runner { get; }
		public RepositoryModel Repository { get; }
		public CommandModel Commands { get; }
		public ProjectsModel Projects { get; }

		public MainModel(RunnerModel runner, RepositoryModel repository, CommandModel commands, ProjectsModel projects)
		{
			Runner = runner;
			Repository = repository;
			Commands = commands;
			Projects = projects;
		}
	}
}
