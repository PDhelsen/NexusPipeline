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

	public partial class CommandFavorite
	{
		public string Label { get; set; } = string.Empty;
		public string CommandLine { get; set; } = string.Empty;
	}

	public partial class CommandContext : ObservableObject, IDisposable
	{
		public ObservableCollection<CommandItem> Commons { get; } = new();
		public ObservableCollection<CommandItem> Extensions { get; } = new();
		public ObservableCollection<CommandFavorite> Favorites { get; } = new();

		[ObservableProperty] private CommandItem? _selected = null;

		private readonly ICommands _commands;
		private readonly IConfigurations _configurations;
		private readonly IRunner _runner;

		public CommandContext(ICommands commands, IConfigurations configurations, IRunner runner, ILogger logger)
		{
			_commands = commands;
			_configurations = configurations;
			_runner = runner;

			_runner.OnRun += OnRunAndExecute;
			_runner.OnExecute += OnRunAndExecute;
			_configurations.OnProjectChanged += OnProjectChanged;

			GenerateCommandList();
			GenerateFavoriteList(_configurations.Project);
		}

		public void Dispose()
		{
			_runner.OnRun -= OnRunAndExecute;
			_runner.OnExecute -= OnRunAndExecute;
			_configurations.OnProjectChanged -= OnProjectChanged;
		}

		partial void OnSelectedChanged(CommandItem? value) => RefreshExecuteButton();
		private void OnRunAndExecute(ExecutorState state, CommandDescriptor? descriptor) => RefreshExecuteButton();
		private void OnProjectChanged(IConfigurationProject? project) { GenerateCommandList(); GenerateFavoriteList(project); }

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

		private bool CanExecuteFavoriteExecute() => !_runner.IsRunning;

		[RelayCommand(CanExecute = nameof(CanExecuteFavoriteExecute))]
		private void ExecturFavorite(CommandFavorite favorite)
		{
			if (favorite == null)
			{
				return;
			}

			_runner.Run(favorite.CommandLine);
		}

		private void GenerateCommandList()
		{
			AddCommands(_commands.GetCommonDescriptors(), Commons);
			AddCommands(_commands.GetExtensionDescriptors(), Extensions);

			void AddCommands(IReadOnlyCollection<CommandDescriptor> commands, ObservableCollection<CommandItem> collection)
			{
				collection.Clear();
				foreach (var descriptor in commands)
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

					collection.Add(command);
				}
			}
		}

		private void GenerateFavoriteList(IConfigurationProject? project)
		{
			if (project == null)
			{
				return;
			}

			Favorites.Clear();
			foreach (var (label, commandLine) in project.Favorites)
			{
				var favorite = new CommandFavorite
				{
					Label = label,
					CommandLine = commandLine
				};

				Favorites.Add(favorite);
			}
		}

		private void RefreshExecuteButton()
		{
			ExecuteCommand.NotifyCanExecuteChanged();
		}
	}
}
