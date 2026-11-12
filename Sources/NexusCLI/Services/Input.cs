using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IInput))]
	internal class ConsoleInput : Input, IDisposable
	{
		public ConsoleInput()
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

		public override async Task<string> GetInput()
		{
			string? input = Console.ReadLine();
			await Task.Delay(100); // Hack to let the time to OnCancelKeyPressed to run 
			return input ?? string.Empty;
		}
	}
}
