using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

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
			Cancel();
		}

		public CancellationToken CreateCancellable()
		{
			if (_cancel != null)
			{
				throw new FlowException("A cancellable is already active");
			}

			_cancel = new CancellationTokenSource();
			return _cancel.Token;
		}

		public CancellationToken GetCancellable()
		{
			if (_cancel == null)
			{
				throw new FlowException("No cancellable available");
			}

			return _cancel.Token;
		}

		public void ReleaseCancellable()
		{
			if (_cancel == null)
			{
				throw new FlowException("No cancellable available");
			}

			_cancel.Dispose();
			_cancel = null;
		}

		public void Cancel()
		{
			if (_cancel == null)
			{
				throw new FlowException("No cancellable available");
			}

			_cancel.Cancel();
		}

		public async Task<string> GetInput()
		{
			string? input = Console.ReadLine();
			await Task.Delay(100); // Hack to let the time to OnCancelKeyPressed to run 
			return input ?? string.Empty;
		}
	}
}
