using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Services;
using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Runner;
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

	public partial class CommandContext : ObservableObject, IDisposable
	{
		public ObservableCollection<CommandItem> Commands { get; } = new();
		[ObservableProperty] private CommandItem? _selected = null;

		private readonly ICommands _commands;
		private readonly IConfigurations _configurations;
		private readonly IRunner _runner;
		private readonly ILogger _logger;

		public CommandContext(ICommands commands, IConfigurations configurations, IRunner runner, ILogger logger)
		{
			_commands = commands;
			_configurations = configurations;
			_runner = runner;
			_logger = logger;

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
		private async Task Execute()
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

			var commandline = builder.ToString();
			var result = await _runner.Execute(commandline);
			DisplayResult(commandline, result);
		}

		private bool CanExecuteExecute()
		{
			return Selected != null && !_runner.IsRunning;
		}

		private void DisplayResult(string cmdline, RunnerResults result)
		{
			_logger.Important($"Executed: {cmdline} exited with {result.Status} (ExitCode: {result.ExitCode})");
			_logger.Important("Output:");
			foreach (var (field, value) in result.Result)
			{
				_logger.Info($"{field}: {value}");
			}
			if (result.Messages.Count > 0)
			{
				_logger.Important("Messages:");
				foreach (var message in result.Messages)
				{
					_logger.Info(message);
				}
			}
			if (result.Files.Count > 0)
			{
				_logger.Important("Files:");
				foreach (var file in result.Files)
				{
					_logger.Info(file);
				}
			}

			_logger.Log(string.Empty, LoggerStyle.Info, false);
		}
	}
}
