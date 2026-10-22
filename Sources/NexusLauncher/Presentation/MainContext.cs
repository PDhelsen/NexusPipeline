using NexusLauncher.Adapter;
using NexusLauncher.Utils.WPF;
using System.Windows.Input;

namespace NexusLauncher.Presentation
{
	public class MainContext : Observable
	{
		private readonly OperationExecutor _executor;
		private CancellationTokenSource _cancel;

		private Command _executeCommand;
		public ICommand ExecuteCommand => _executeCommand;

		private Command _cancelCommand;
		public ICommand CancelCommand => _cancelCommand;

		private string _input;
		public string Input
		{
			get => _input;
			set { _input = value; OnPropertyChanged(); }
		}

		private string _output;
		public string Output
		{
			get => _output;
			set { _output = value; OnPropertyChanged(); }
		}

		private bool _isRunning;
		public bool IsRunning
		{
			get => _isRunning;
			private set { _isRunning = value; _executeCommand.NotifyCanExecuteChanged(); }
		}

		public MainContext(OperationExecutor executor)
		{
			_executor = executor;
			_cancel = new CancellationTokenSource();

			_executeCommand = new Command(Execute, CanExecute);
			_cancelCommand = new Command(Cancel);
			_input = string.Empty;
			_output = string.Empty;
			_isRunning = false;
		}

		private async void Execute(object? parameter)
		{
			IsRunning = true;

			_cancel = new CancellationTokenSource();
			ExecutionResult result = await _executor.Execute(Input, _cancel.Token);

			HandleResult(result);

			IsRunning = false;
		}

		private bool CanExecute(object? parameter)
		{
			return !IsRunning;
		}

		private void Cancel(object? parameter)
		{
			_cancel.Cancel();
		}

		private void HandleResult(ExecutionResult result)
		{
			Input = string.Empty;

			Output += result.Output;
			Output += Environment.NewLine;
		}
	}
}
