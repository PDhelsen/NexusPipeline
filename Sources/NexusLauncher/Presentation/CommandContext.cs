using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Services;
using NexusPipeline.Commands;
using NexusPipeline.Configuration;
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

	public partial class CommandContext : ObservableObject, IDisposable
	{
		public ObservableCollection<CommandItem> Commands { get; } = new();
		[ObservableProperty] private CommandItem? _selected = null;

		private readonly ICommands _commands;
		private readonly IConfigurations _configurations;
		private readonly Runner _runner;

		public CommandContext(ICommands commands, IConfigurations configurations, Runner runner)
		{
			_commands = commands;
			_configurations = configurations;
			_runner = runner;

			_configurations.OnProjectChanged += Refresh;
			Refresh(null);
		}

		public void Dispose()
		{
			_configurations.OnProjectChanged -= Refresh;
		}

		private void Refresh(IConfiguration? project)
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

		partial void OnSelectedChanged(CommandItem? value)
		{
			ExecuteCommand.NotifyCanExecuteChanged();
		}

		[RelayCommand(CanExecute = nameof(CanExecuteExecute))]
		private void Execute()
		{
			if (Selected == null)
			{
				return;
			}

			List<string> tokens = new List<string>() { Selected.Label };
			foreach (var field in Selected.Fields)
			{
				tokens.Add($"-{field.Label.ToLower()}");
				tokens.Add(field.Value);
			}

			_runner.Execute(Selected.Label, tokens.ToArray());
		}

		private bool CanExecuteExecute()
		{
			return Selected != null && !_runner.IsRunning;
		}
	}
}
