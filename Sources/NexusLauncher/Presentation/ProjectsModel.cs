using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

	public partial class ProjectsModel : ObservableObject, IDisposable
	{
		public ObservableCollection<ProjectItem> Projects { get; } = new();

		[ObservableProperty] private ProjectItem? _selected = null;

		private readonly IConfigurations _configurations;
		private readonly IServices _services;
		private readonly IRunner _runner;
		private readonly IInput _input;

		public ProjectsModel(IConfigurations configurations, IServices services, IRunner runner, IInput input)
		{
			_configurations = configurations;
			_services = services;
			_runner = runner;
			_input = input;

			_configurations.OnProjectChanged += OnProjectChanged;
			_configurations.OnProjectsChanged += OnProjectsChanged;

			GenerateProjectList();
		}

		public void Dispose()
		{
			_configurations.OnProjectChanged -= OnProjectChanged;
			_configurations.OnProjectsChanged -= OnProjectsChanged;
		}

		partial void OnSelectedChanged(ProjectItem? value) { var _ = SetActiveProject(value!); }
		private void OnProjectChanged(IConfigurationProject? project) => RefreshSelected();
		private void OnProjectsChanged(IConfigurationProject? project, bool state) => GenerateProjectList();

		[RelayCommand]
		private async Task AddProject()
		{
			string path = await _input.OpenFileDialogue("Select Project", string.Empty, true);
			await _runner.Run($"project.add -path {path}");
		}

		[RelayCommand]
		private async Task CreateProject()
		{
			string path = await _input.OpenFileDialogue("Select Project", string.Empty, true);
			await _runner.Run($"project.create -path {path}");
		}

		[RelayCommand]
		private async Task RemoveProject(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			await _runner.Run($"project.remove -path {item.Path}");
		}

		[RelayCommand]
		private async Task DeleteProject(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			await _runner.Run($"project.delete -path {item.Path}");
		}

		[RelayCommand]
		private async Task SetActiveProject(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			await _runner.Run($"project.setactive -path {item.Path}");
		}

		[RelayCommand]
		private async Task ShowInExplorer(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			await _runner.Run($"project.show -path {item.Path}");
		}

		[RelayCommand]
		private void OpenConfigurations()
		{
			var window = _services.Create<SettingWindow>();
			window.Owner = Application.Current.MainWindow;
			window.ShowDialog();
		}

		private void GenerateProjectList()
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

			RefreshSelected();
		}

		private void RefreshSelected()
		{
			string path = _configurations.Project?.Root ?? string.Empty;
			ProjectItem? item = Projects.Where(p => p.Path == path).FirstOrDefault();
			if (item == Selected)
			{
				return;
			}

			Selected = item;
		}
	}
}
