using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IInput))]
	internal class InputCLI : IInput, IDisposable
	{
		private readonly IRunner _runner;

		public InputCLI(IRunner runner)
		{
			_runner = runner;

			Console.Title = "Nexus CLI";
			Console.CancelKeyPress += OnCancelKeyPressed;
		}

		public void Dispose()
		{
			Console.CancelKeyPress -= OnCancelKeyPressed;
		}

		private void OnCancelKeyPressed(object? sender, ConsoleCancelEventArgs e)
		{
			e.Cancel = _runner.IsRunning;
			if (e.Cancel)
			{
				_runner.Cancel();
			}
		}

		public async Task<string> GetInput()
		{
			string? input = Console.ReadLine();
			await Task.Delay(100); // Hack to let the time to OnCancelKeyPressed to run 
			return input ?? string.Empty;
		}

		public async Task<bool> GetConfirmation(string message = "")
		{
			message = !string.IsNullOrEmpty(message) ? message : "Do you confirm ?";
			Console.WriteLine(message);
			Console.WriteLine("Y/N ?");

			string result = await GetInput();
			return result == "Y";
		}

		public Task<string> OpenFileDialogue(string title, string path, bool directory = false)
		{
			Console.WriteLine("Enter path:");
			return GetInput();
		}
	}
}
