using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;
using System.Collections.ObjectModel;

namespace NexusLauncher.Presentation
{
	public partial class CommandField : ObservableObject
	{
		public string Label { get; init; } = string.Empty;
		[ObservableProperty] private string _value = string.Empty;
	}

	public partial class CommandItem : ObservableObject
	{
		public string Label { get; init; } = string.Empty;
		public ObservableCollection<CommandField> Fields { get; init; } = new ();
	}

	public partial class CommandShortcut
	{
		public string Label { get; set; } = string.Empty;
		public string CommandLine { get; set; } = string.Empty;
	}

	public partial class CommandModel : ObservableObject, IDisposable
	{
		public ObservableCollection<CommandItem> Commands { get; } = new();
		public ObservableCollection<CommandShortcut> Shortcuts { get; } = new();

		[ObservableProperty] private CommandItem? _selected = null;

		private readonly ICommands _commands;
		private readonly IConfigurations _configurations;
		private readonly IRunner _runner;

		public CommandModel(ICommands commands, IConfigurations configurations, IRunner runner, ILogger logger)
		{
			_commands = commands;
			_configurations = configurations;
			_runner = runner;

			_runner.OnRun += OnRunAndExecute;
			_runner.OnExecute += OnRunAndExecute;
			_configurations.OnProjectChanged += OnProjectChanged;

			GenerateCommandsList();
			GenerateShortcutsList(_configurations.Project);
		}

		public void Dispose()
		{
			_runner.OnRun -= OnRunAndExecute;
			_runner.OnExecute -= OnRunAndExecute;
			_configurations.OnProjectChanged -= OnProjectChanged;
		}

		partial void OnSelectedChanged(CommandItem? value) => RefreshExecuteButton();
		private void OnRunAndExecute(ExecutorState state, CommandDescriptor? descriptor) => RefreshExecuteButton();
		private void OnProjectChanged(IConfigurationProject? project) { GenerateCommandsList(); GenerateShortcutsList(project); }

		public bool IsCommandSelectionEnabled => !_runner.IsRunning;
		private bool CanExecuteExecute() => Selected != null && !_runner.IsRunning;

		[RelayCommand(CanExecute = nameof(CanExecuteExecute))]
		private async Task Execute()
		{
			if (Selected == null)
			{
				return;
			}

			var commandline = Parser.BuildCommandline(Selected.Label, Selected.Fields.ToDictionary(k => k.Label, v => v.Value));
			await _runner.Run(commandline);
		}

		private bool CanExecuteShortcutExecute() => !_runner.IsRunning;

		[RelayCommand(CanExecute = nameof(CanExecuteShortcutExecute))]
		private async Task ExectureShortcut(CommandShortcut shortcut)
		{
			if (shortcut == null)
			{
				return;
			}

			Selected = null;
			await _runner.Run(shortcut.CommandLine);
		}

		private void GenerateCommandsList()
		{
			var commands = _commands.GetAllDescriptors().OrderBy(d => d.Commandlet);

			Commands.Clear();
			foreach (var descriptor in commands)
			{
				var command = new CommandItem
				{
					Label = descriptor.Commandlet,
					Fields = new()
				};

				var defaultValue = Reflection.GetArgumentDefaultValues(descriptor);
				foreach (var (key, value) in defaultValue)
				{
					var field = new CommandField
					{
						Label = key,
						Value = value
					};
					command.Fields.Add(field);
				}

				Commands.Add(command);
			}
		}

		private void GenerateShortcutsList(IConfigurationProject? project)
		{
			if (project == null)
			{
				return;
			}

			var commands = project.Shortcuts.OrderBy(s => s.Key);

			Shortcuts.Clear();
			foreach (var (label, commandLine) in commands)
			{
				var shortcut = new CommandShortcut
				{
					Label = label,
					CommandLine = commandLine
				};

				Shortcuts.Add(shortcut);
			}
		}

		private void RefreshExecuteButton()
		{
			ExecuteCommand.NotifyCanExecuteChanged();
			ExectureShortcutCommand.NotifyCanExecuteChanged();

			OnPropertyChanged(nameof(IsCommandSelectionEnabled));
		}
	}
}
