using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Misc;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;
using NexusPipeline.Services.Interfaces;
using System.Collections.ObjectModel;
using Utils = NexusPipeline.Misc.Utils;

namespace NexusLauncher.Presentation
{
	public partial class RepositoryFile : ObservableObject
	{
		public string Path { get; init; } = string.Empty;
		public GitFileState State { get; init; }

		[ObservableProperty] private bool _selected = true;
	}

	public partial class RepositoryModel : PipelineFacade
	{
		public ObservableCollection<RepositoryFile> Files { get; } = new();
		[ObservableProperty]
		private string _message = string.Empty;
		[ObservableProperty]
		private bool _amend = false;
		private string Selected => string.Join(";", Files.Where(e => e.Selected).Select(e => e.Path));

		protected override IRelayCommand[] RelayCommands => new IRelayCommand[]
		{
			RefreshCommand,
			DiffCommand,
			ResetCommand,
			CommitCommand,
		};

		public RepositoryModel(IRunner runner, IConfigurations configurations) : base(runner, configurations)
		{
			var _ = Refresh();
			Repaint();
		}

		partial void OnMessageChanged(string value) => Repaint();
		protected override async void OnProjectChangedAndFinishRunning() { await Refresh(); }

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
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

					entry.PropertyChanged += (_, _) => Repaint();
					Files.Add(entry);
				}
			}

			Repaint();
		}

		private bool CanDiff() => NotRunning && !string.IsNullOrEmpty(Selected);
		[RelayCommand(CanExecute = nameof(CanDiff))]
		private async Task Diff()
		{
			await _runner.Run($"git.diff -files {Selected}");
		}

		private bool CanReset() => NotRunning && !string.IsNullOrEmpty(Selected);
		[RelayCommand(CanExecute = nameof(CanReset))]
		private async Task Reset()
		{
			ExecutorResult result = await _runner.Run($"git.reset -files {Selected}");
			if (result.Status == Status.Succeeded)
			{
				await Refresh();
			}
		}

		private bool CanCommit() => NotRunning && !string.IsNullOrEmpty(Selected) && !string.IsNullOrWhiteSpace(Message);
		[RelayCommand(CanExecute = nameof(CanCommit))]
		private async Task Commit()
		{
			ExecutorResult result = await _runner.Run($"git.commit -files {Selected} -message {Utils.Quote(Message)} -amend {Amend}");
			if (result.Status == Status.Succeeded)
			{
				await Refresh();
			}
		}
	}
}
