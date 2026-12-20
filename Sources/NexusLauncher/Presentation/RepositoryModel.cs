using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;
using NexusPipeline.Services.Interfaces;
using System.Collections.ObjectModel;

namespace NexusLauncher.Presentation
{
	public partial class RepositoryFile : ObservableObject
	{
		public string Path { get; init; } = string.Empty;
		public GitFileState State { get; init; }

		[ObservableProperty] private bool _selected = true;
	}

	public partial class RepositoryModel : ObservableObject, IDisposable
	{
		public ObservableCollection<RepositoryFile> Files { get; } = new();

		[ObservableProperty]
		private string _message = string.Empty;
		[ObservableProperty]
		private bool _amend = false;

		private readonly IConfigurations _configurations;
		private readonly IRunner _runner;

		private string Selected => string.Join(";", Files.Where(e => e.Selected).Select(e => e.Path));

		public RepositoryModel(IConfigurations configurations, IRunner runner)
		{
			_configurations = configurations;
			_runner = runner;

			_configurations.OnProjectChanged += OnProjectChanged;
			OnProjectChanged(null);
		}

		public void Dispose()
		{
			_configurations.OnProjectChanged -= OnProjectChanged;
		}

		partial void OnMessageChanged(string value) => RefreshCommands();
		private void OnProjectChanged(IConfigurationProject? project) => App.Current.Dispatcher.InvokeAsync(Refresh);

		private bool CanRefresh() => !_runner.IsRunning;
		[RelayCommand(CanExecute = nameof(CanRefresh))]
		private async Task Refresh()
		{
			Message = string.Empty;
			Amend = false;
			Files.Clear();

			ExecutorResult result = await _runner.Run($"git.status");
			if (result.Status == Status.Succeeded)
			{
				Dictionary<string, string> states = Parser.ParseCommandArgDict(result.Parsed["Files"]);
				foreach (var file in states)
				{
					var entry = new RepositoryFile
					{
						Path = file.Key,
						State = Enum.Parse<GitFileState>(file.Value),
					};

					entry.PropertyChanged += (_, _) => RefreshCommands();
					Files.Add(entry);
				}
			}

			RefreshCommands();
		}

		private bool CanDiff() => !_runner.IsRunning && !string.IsNullOrEmpty(Selected);
		[RelayCommand(CanExecute = nameof(CanDiff))]
		private async Task Diff()
		{
			await _runner.Run($"git.diff -files {Selected}");
		}

		private bool CanReset() => !_runner.IsRunning && !string.IsNullOrEmpty(Selected);
		[RelayCommand(CanExecute = nameof(CanReset))]
		private async Task Reset()
		{
			ExecutorResult result = await _runner.Run($"git.reset -files {Selected}");
			if (result.Status == Status.Succeeded)
			{
				await Refresh();
			}
		}

		private bool CanCommit() => !_runner.IsRunning && !string.IsNullOrEmpty(Selected) && !string.IsNullOrWhiteSpace(Message);
		[RelayCommand(CanExecute = nameof(CanCommit))]
		private async Task Commit()
		{
			ExecutorResult result = await _runner.Run($"git.commit -files {Selected} -message {Message} -amend {Amend}");
			if (result.Status == Status.Succeeded)
			{
				await Refresh();
			}
		}

		private void RefreshCommands()
		{
			RefreshCommand.NotifyCanExecuteChanged();
			DiffCommand.NotifyCanExecuteChanged();
			ResetCommand.NotifyCanExecuteChanged();
			CommitCommand.NotifyCanExecuteChanged();
		}
	}
}
