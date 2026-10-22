using NexusCLI.Adapter;

namespace NexusCLI.Presentation
{
	public class CommandLineInterface : IDisposable
	{
		private readonly CommandExecutor _executor;
		private CancellationTokenSource _cancel;

		public CommandLineInterface(CommandExecutor executor)
		{
			_executor = executor;
			_cancel = new CancellationTokenSource();

			Console.CancelKeyPress += OnCancelKeyPressed;
		}

		public void Dispose()
		{
			Console.CancelKeyPress -= OnCancelKeyPressed;

			_cancel.Dispose();
		}

		private void OnCancelKeyPressed(object? sender, ConsoleCancelEventArgs e)
		{
			e.Cancel = true;
			Cancel();
		}

		public async Task<int> Run()
		{
			while (true)
			{
				Console.WriteLine("Enter a command:");
				string? line = Console.ReadLine();

				_cancel = new CancellationTokenSource();
				ExecutionResult result = await _executor.Execute(line, _cancel.Token);

				HandleResult(result);
				if (result.Terminate)
				{
					return result.ExitCode;
				}
			}
		}

		public async Task<int> Execute(string[] args)
		{
			_cancel = new CancellationTokenSource();
			ExecutionResult result = await _executor.Execute(args, _cancel.Token);

			HandleResult(result);
			return result.ExitCode;
		}

		public void Cancel()
		{
			_cancel.Cancel();
		}

		private void HandleResult(ExecutionResult result)
		{
			Console.Write(result.Output);
			Console.Write(Environment.NewLine);
		}
	}
}
