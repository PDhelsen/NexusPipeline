using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Misc;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace NexusLauncher.Presentation
{
	public partial class ProjectItem : ObservableObject
	{
		public string Label { get; init; } = string.Empty;
		public string Path { get; init; } = string.Empty;
	}

	public partial class ProjectsModel : PipelineFacade
	{
		public ObservableCollection<ProjectItem> Projects { get; } = new();

		[ObservableProperty] private ProjectItem? _selected = null;

		protected override IRelayCommand[] RelayCommands => new IRelayCommand[]
		{
			AddProjectCommand,
			CreateProjectCommand,
			RemoveProjectCommand,
			DeleteProjectCommand,
			SetActiveProjectCommand,
			ShowInExplorerCommand,
			OpenConfigurationsCommand
		};

		private readonly IServices _services;
		private readonly IInput _input;

		public ProjectsModel(IRunner runner, IConfigurations configurations, IServices services, IInput input) : base(runner, configurations)
		{
			_services = services;
			_input = input;

			Regenerate();
			Repaint();
		}

		partial void OnSelectedChanged(ProjectItem? value) { var _ = SetActiveProject(value); }
		protected override void OnProjectChanged(IConfigurationProject? project) => Update();
		protected override void OnProjectsChanged(IConfigurationProject? project, bool state) => Regenerate();

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private async Task AddProject()
		{
			string path = await _input.OpenFileDialogue("Select Project", string.Empty, true);
			await _runner.Run($"project.add -path {path}");
		}

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private async Task CreateProject()
		{
			string path = await _input.OpenFileDialogue("Select Project", string.Empty, true);
			await _runner.Run($"project.create -path {path}");
		}

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private async Task RemoveProject(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			await _runner.Run($"project.remove -path {item.Path}");
		}

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private async Task DeleteProject(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			await _runner.Run($"project.delete -path {item.Path}");
		}

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private async Task SetActiveProject(ProjectItem? item)
		{
			if (ProjectAreInSync())
			{
				return;
			}

			await _runner.Run($"project.setactive -path {item?.Path ?? string.Empty}");
		}

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private async Task ShowInExplorer(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			await _runner.Run($"project.show -path {item.Path}");
		}

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private void OpenConfigurations()
		{
			var window = _services.Create<SettingWindow>();
			window.Owner = Application.Current.MainWindow;
			window.ShowDialog();
		}

		private void Regenerate()
		{
			var projects = _configurations.Projects.OrderBy(p => p.Root);

			Projects.Clear();
			foreach (var project in projects)
			{
				var item = new ProjectItem
				{
					Label = project.Name,
					Path = project.Root
				};

				Projects.Add(item);
			}

			Update();
		}

		private void Update()
		{
			if (ProjectAreInSync())
			{
				return;
			}

			ProjectItem? item = Projects.Where(p => p.Path == _configurations.User.Active).FirstOrDefault();
			Selected = item;
		}

		private bool ProjectAreInSync()
		{
			string activePath = _configurations.Project?.Root ?? string.Empty;
			string selectedPath = Selected?.Path ?? string.Empty;
			return selectedPath == activePath;
		}
	}
}
