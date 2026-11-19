using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using System.Collections.ObjectModel;

namespace NexusLauncher.Presentation
{
	public partial class RunnerContext : ObservableObject, IDisposable
	{
		public ObservableCollection<string> Logs { get; } = new();

		private readonly IExecutor _executor;
		private readonly ILogger _logger;
		private readonly IInput _input;

		public RunnerContext(IExecutor executor, ILogger logger, IInput input)
		{
			_executor = executor;
			_logger = logger;
			_input = input;

			_executor.OnExecute += Refresh;
			_logger.OnLog += Print;
		}

		public void Dispose()
		{
			_executor.OnExecute -= Refresh;
			_logger.OnLog -= Print;
		}

		private void Refresh(ExecutionState state)
		{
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
			return true;
		}

		[RelayCommand]
		private void Clear()
		{
			Logs.Clear();
		}
	}
}
