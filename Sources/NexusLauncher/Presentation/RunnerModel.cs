using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using System.Collections.ObjectModel;

namespace NexusLauncher.Presentation
{
	public struct LogEntry
	{
		public string Message { get; set; }
		public LoggerStyle Style { get; set; }
	}

	public partial class RunnerModel : ObservableObject, IDisposable
	{
		public ObservableCollection<LogEntry> Logs { get; } = new();
		[ObservableProperty] private string _running = string.Empty;

		private readonly IRunner _runner;
		private readonly ILogger _logger;
		private readonly IInput _input;

		public RunnerModel(IRunner runner, ILogger logger, IInput input)
		{
			_runner = runner;
			_logger = logger;
			_input = input;

			_runner.OnRun += OnRunAndExecute;
			_runner.OnExecute += OnRunAndExecute;
			_logger.OnLog += OnLog;
		}

		public void Dispose()
		{
			_runner.OnRun -= OnRunAndExecute;
			_runner.OnExecute -= OnRunAndExecute;
			_logger.OnLog -= OnLog;
		}

		private void OnRunAndExecute(ExecutorState state, CommandDescriptor? descriptor) { RefreshRunningLabel(); RefreshCancelButton(); }
		private void OnLog(string message, LoggerStyle style) => Print(message, style);

		private bool CanCancel() => _input.TryGetCancellable() != CancellationToken.None;

		[RelayCommand(CanExecute = nameof(CanCancel))]
		private void Cancel()
		{
			_input.Cancel();
		}

		[RelayCommand]
		private void Clear()
		{
			Logs.Clear();
		}

		private void RefreshRunningLabel()
		{
			Running = string.Join(" - ", _runner.Running.Select(c => c?.Commandlet ?? string.Empty));
		}

		private void RefreshCancelButton()
		{
			CancelCommand.NotifyCanExecuteChanged();
		}

		private void Print(string message, LoggerStyle style)
		{
			App.Current.Dispatcher.Invoke(() =>
			{
				Logs.Add(new LogEntry
				{
					Message = message,
					Style = style
				});
			});
		}
	}
}
