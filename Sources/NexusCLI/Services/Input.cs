using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IInput))]
	internal class Input : IInput, IDisposable
	{
		private CancellationTokenSource? _cancel;

		public Input()
		{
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

		public string GetParseableInput()
		{
			string? line = Console.ReadLine();
			return line ?? string.Empty;
		}

		public CancellationToken GetCancellable()
		{
			_cancel = new CancellationTokenSource();
			return _cancel.Token;
		}
	}
}
