using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using System.Text;

namespace NexusCLI.Services
{
	internal struct ConsoleManualCancel : IDisposable
	{
		private bool _previous;

		public ConsoleManualCancel()
		{
			_previous = Console.TreatControlCAsInput;
			Console.TreatControlCAsInput = true;
		}

		public void Dispose()
		{
			Console.TreatControlCAsInput = _previous;
		}
	}

	[Service(ServiceLifetime.Singleton, typeof(IInput))]
	internal class Input : IInput, IDisposable
	{
		private List<string> _history = new List<string>();
		private CancellationTokenSource? _cancel;

		public Input()
		{
			Console.Title = "Nexus CLI";
			Console.TreatControlCAsInput = false;
			Console.CancelKeyPress += OnCancelKeyPressed;
		}

		public void Dispose()
		{
			Console.CancelKeyPress -= OnCancelKeyPressed;

			_cancel?.Dispose();
		}

		private void OnCancelKeyPressed(object? sender, ConsoleCancelEventArgs e)
		{
			e.Cancel = true;
			_cancel?.Cancel();
		}

		public CancellationToken CreateCancellable()
		{
			_cancel?.Dispose();
			_cancel = new CancellationTokenSource();
			return _cancel.Token;
		}

		public string GetInput()
		{
			using var _ = new ConsoleManualCancel();
			var buffer = new StringBuilder();
			int history = _history.Count;

			while (true)
			{
				var key = Console.ReadKey(intercept: true);

				if (key.Key == ConsoleKey.C && key.Modifiers.HasFlag(ConsoleModifiers.Control))
				{
					_cancel?.Cancel();
					return string.Empty;
				}

				if (key.Key == ConsoleKey.Enter)
				{
					Console.WriteLine();

					string command = buffer.ToString();
					if (!string.IsNullOrWhiteSpace(command))
					{
						_history.Add(command);
					}
					return command;
				}

				if (key.Key == ConsoleKey.UpArrow || key.Key == ConsoleKey.DownArrow)
				{
					history = key.Key == ConsoleKey.UpArrow ?
						(history > 0 ? --history : history) :
						(history < _history.Count ? ++history : history);

					buffer.Clear();
					if (history < _history.Count)
						buffer.Append(_history[history]);

					Console.Write("\r" + buffer + "\u001b[K");
				}

				if (key.Key == ConsoleKey.Backspace)
				{
					if (buffer.Length > 0)
					{
						buffer.Length--;
						Console.Write("\b \b");
					}

					continue;
				}

				if (!char.IsControl(key.KeyChar))
				{
					buffer.Append(key.KeyChar);
					Console.Write(key.KeyChar);
				}
			}
		}
	}
}
