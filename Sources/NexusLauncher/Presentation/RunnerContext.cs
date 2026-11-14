using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Services;
using NexusPipeline.Services.Common;
using System.Collections.ObjectModel;

namespace NexusLauncher.Presentation
{
	public partial class RunnerContext : ObservableObject, IDisposable
	{
		public string Running => _runner.Running;
		public ObservableCollection<string> Logs { get; } = new();

		private readonly Runner _runner;
		private readonly ILogger _logger;

		public RunnerContext(Runner runner, ILogger logger)
		{
			_runner = runner;
			_logger = logger;

			_runner.OnRun += Refresh;
			_logger.OnLog += Print;
		}

		public void Dispose()
		{
			_runner.OnRun -= Refresh;
			_logger.OnLog -= Print;
		}

		private void Refresh()
		{
			OnPropertyChanged(nameof(Running));
			ExecuteCommand.NotifyCanExecuteChanged();
			CancelCommand.NotifyCanExecuteChanged();
		}

		private void Print(string message, LoggerStyle style)
		{
			App.Current.Dispatcher.Invoke(() =>
			{
				Logs.Add(message);
			});
		}

		[RelayCommand(CanExecute = nameof(CanExecute))]
		private void Execute()
		{
			_runner.Execute();
		}

		private bool CanExecute()
		{
			return !_runner.IsRunning;
		}

		[RelayCommand(CanExecute = nameof(CanCancel))]
		private void Cancel()
		{
			_runner.Cancel();
		}

		private bool CanCancel()
		{
			return _runner.IsRunning;
		}

		[RelayCommand]
		private void Clear()
		{
			Logs.Clear();
		}
	}
}
