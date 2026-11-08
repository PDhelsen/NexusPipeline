using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using System.Text;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IInput))]
	internal class Input : IInput, IDisposable
	{
		private CancellationTokenSource? _cancel;

		public Input()
		{
			Console.Title = "Nexus CLI";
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

		public async Task<string> GetInput()
		{
			string? input = Console.ReadLine();
			await Task.Delay(100); // Hack to let the time to OnCancelKeyPressed to run 
			return input ?? string.Empty;
		}
	}
}
