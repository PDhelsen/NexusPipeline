using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Misc;
using NexusPipeline.Commands;
using NexusPipeline.Configuration;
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

	public partial class CommandModel : PipelineFacade
	{
		public ObservableCollection<CommandItem> Commands { get; } = new();
		public ObservableCollection<CommandShortcut> Shortcuts { get; } = new();

		[ObservableProperty] private CommandItem? _selected = null;

		protected override IRelayCommand[] RelayCommands => new IRelayCommand[] { ExecuteCommand, ExectureShortcutCommand };

		private readonly ICommands _commands;

		public CommandModel(IRunner runner, IConfigurations configurations, ICommands commands) : base(runner, configurations)
		{
			_commands = commands;

			Regenerate(_configurations.Project);
			Repaint();
		}

		partial void OnSelectedChanged(CommandItem? value) => Repaint();
		protected override void OnProjectChanged(IConfigurationProject? project) => Regenerate(project);

		private bool CanExecuteExecute() => NotRunning && Selected != null;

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

		[RelayCommand(CanExecute = nameof(IsNotRunning))]
		private async Task ExectureShortcut(CommandShortcut shortcut)
		{
			if (shortcut == null)
			{
				return;
			}

			Selected = null;
			await _runner.Run(shortcut.CommandLine);
		}

		private void Regenerate(IConfigurationProject? project)
		{
			Selected = null;
			Commands.Clear();

			var commands = _commands.GetAllDescriptors().OrderBy(d => d.Commandlet);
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

			Shortcuts.Clear();
			if (project == null)
			{
				return;
			}

			var shortcuts = project.Shortcuts.OrderBy(s => s.Key);
			foreach (var (label, commandLine) in shortcuts)
			{
				var shortcut = new CommandShortcut
				{
					Label = label,
					CommandLine = commandLine
				};

				Shortcuts.Add(shortcut);
			}
		}
	}
}
