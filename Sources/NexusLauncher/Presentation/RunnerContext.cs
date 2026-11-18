using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Runner;
using NexusPipeline.Services.Common;
using System.Collections.ObjectModel;

namespace NexusLauncher.Presentation
{
	public partial class RunnerContext : ObservableObject, IDisposable
	{
		[ObservableProperty] private string _running = string.Empty;
		public ObservableCollection<string> Logs { get; } = new();

		private readonly IRunner _runner;
		private readonly ILogger _logger;
		private readonly IInput _input;

		public RunnerContext(IRunner runner, ILogger logger, IInput input)
		{
			_runner = runner;
			_logger = logger;
			_input = input;

			_runner.OnExecute += Refresh;
			_logger.OnLog += Print;
		}

		public void Dispose()
		{
			_runner.OnExecute -= Refresh;
			_logger.OnLog -= Print;
		}

		private void Refresh(string running, string current, RunnerState state)
		{
			Running = running;
			CancelCommand.NotifyCanExecuteChanged();
		}

		private void Print(string message, LoggerStyle style)
		{
			App.Current.Dispatcher.Invoke(() =>
			{
				Logs.Add(message);
			});
		}

		[RelayCommand(CanExecute = nameof(CanCancel))]
		private void Cancel()
		{
			_input.Cancel();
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
