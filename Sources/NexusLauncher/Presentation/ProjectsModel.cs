using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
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

		public ProjectsModel(IConfigurations configurations, IServices services)
		{
			_configurations = configurations;
			_services = services;

			_configurations.OnProjectChanged += OnProjectChanged;
			_configurations.OnProjectsChanged += OnProjectsChanged;

			GenerateProjectList();
		}

		public void Dispose()
		{
			_configurations.OnProjectChanged -= OnProjectChanged;
			_configurations.OnProjectsChanged -= OnProjectsChanged;
		}

		partial void OnSelectedChanged(ProjectItem? value) => SetProject(value?.Path ?? string.Empty);
		private void OnProjectChanged(IConfigurationProject? project) => RefreshSelected();
		private void OnProjectsChanged(IConfigurationProject? project, bool state) => GenerateProjectList();

		[RelayCommand]
		private void AddProject()
		{
			var dialog = new OpenFolderDialog
			{
				Title = "Select a Nexus project root",
			};

			if (dialog.ShowDialog() == true)
			{
				AddProject(dialog.FolderName);
			}
		}

		[RelayCommand]
		private void CreateProject()
		{
			
		}

		[RelayCommand]
		private void RemoveProject(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			RemoveProject(item.Path);
		}

		[RelayCommand]
		private void DeleteProject(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}
		}

		[RelayCommand]
		private void ShowInExplorer(ProjectItem item)
		{
			if (item == null)
			{
				return;
			}

			ShowInExplorer(item.Path);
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

		private void AddProject(string path)
		{
			_configurations.AddProject(path);
		}

		private void RemoveProject(string path)
		{
			_configurations.RemoveProject(path);
		}

		private void SetProject(string path)
		{
			_configurations.SetActiveProject(path);
		}

		private void ShowInExplorer(string path)
		{
			if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
			{
				return;
			}

			ProcessStartInfo start = new ProcessStartInfo()
			{
				FileName = "explorer.exe",
				ArgumentList = { path },
			};

			Process.Start(start);
		}
	}
}
