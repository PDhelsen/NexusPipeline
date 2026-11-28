using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusCLI.Presentation
{
	public class CommandLineInterface : IDisposable
	{
		private readonly IRunner _runner;
		private readonly IInput _input;
		private readonly ILogger _logger;

		public CommandLineInterface(IRunner runner, IInput input, ILogger logger)
		{
			_runner = runner;
			_input = input;
			_logger = logger;

			_logger.OnLog += OnLog;
		}

		public void Dispose()
		{
			_logger.OnLog -= OnLog;
		}

		private void OnLog(string message, LogLevel style) => Print(message, style);

		public async Task<int> Run()
		{
			while (true)
			{
				_logger.Info("Enter a command:");

				var cancellable = _input.CreateCancellable();
				var line = await _input.GetInput();

				_logger.Log(string.Empty, LogLevel.Info, false);

				ExecutorResults result = await _runner.Run(line, cancellable);

				_input.ReleaseCancellable();
				if (result.Status.ShouldTerminate())
				{
					return result.ExitCode;
				}
			}
		}

		public async Task<int> Run(string line)
		{
			ExecutorResults result = await _runner.Run(line);

			return result.ExitCode;
		}

		private void Print(string message, LogLevel style)
		{
			bool error = style == LogLevel.Error || style == LogLevel.Exception;
			Console.ForegroundColor = style switch
			{
				LogLevel.Info => ConsoleColor.White,
				LogLevel.Important => ConsoleColor.Green,
				LogLevel.Warning => ConsoleColor.Yellow,
				LogLevel.Error => ConsoleColor.Red,
				LogLevel.Exception => ConsoleColor.Magenta,
				_ => ConsoleColor.White
			};

			var stream = error ? Console.Error : Console.Out;
			stream.WriteLine(message);
		}
	}
}
