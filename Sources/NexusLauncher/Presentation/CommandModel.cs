using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;
using System.Collections.ObjectModel;
using System.Text;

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

		private bool CanExecuteExecute() => Selected != null && !_runner.IsRunning;

		[RelayCommand(CanExecute = nameof(CanExecuteExecute))]
		private void Execute()
		{
			if (Selected == null)
			{
				return;
			}

			StringBuilder builder = new StringBuilder();
			builder.Append(Selected.Label);
			foreach (var field in Selected.Fields)
			{
				builder.Append(Parser.Separator);
				builder.Append($"-{field.Label.ToLower()}");
				builder.Append(Parser.Separator);
				builder.Append($"\"{field.Value}\"");
			}

			_runner.Run(builder.ToString());
		}

		private bool CanExecuteShortcutExecute() => !_runner.IsRunning;

		[RelayCommand(CanExecute = nameof(CanExecuteShortcutExecute))]
		private void ExectureShortcut(CommandShortcut shortcut)
		{
			if (shortcut == null)
			{
				return;
			}

			_runner.Run(shortcut.CommandLine);
		}

		private void GenerateCommandsList()
		{
			Commands.Clear();
			foreach (var descriptor in _commands.GetAllDescriptors())
			{
				var command = new CommandItem
				{
					Label = descriptor.Commandlet,
					Fields = new()
				};
				foreach (var (property, attribute) in descriptor.Properties)
				{
					var field = new CommandField
					{
						Label = property.Name,
						Value = string.Empty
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

			Shortcuts.Clear();
			foreach (var (label, commandLine) in project.Shortcuts)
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
		}
	}
}
