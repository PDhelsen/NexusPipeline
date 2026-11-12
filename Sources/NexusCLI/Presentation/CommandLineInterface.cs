using NexusCLI.Services;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusCLI.Presentation
{
	public class CommandLineInterface : IDisposable
	{
		private readonly Runner _runner;
		private readonly IInput _input;
		private readonly ILogger _logger;

		public CommandLineInterface(Runner runner, IInput input, ILogger logger)
		{
			_runner = runner;
			_input = input;
			_logger = logger;

			_logger.OnLog += Print;
		}

		public void Dispose()
		{
			_logger.OnLog -= Print;
		}

		public async Task<int> Run()
		{
			while (true)
			{
				_logger.Info("Enter a command:");

				var cancellable = _input.CreateCancellable();
				var line = await _input.GetInput();

				_logger.Log(string.Empty, LoggerStyle.Info, false);

				Result result = await _runner.Execute(line, cancellable);
				if (result.Status.ShouldTerminate())
				{
					return result.ExitCode;
				}
			}
		}

		public async Task<int> Execute(string line)
		{
			Result result = await _runner.Execute(line);
			return result.ExitCode;
		}

		private void Print(string message, LoggerStyle style)
		{
			bool error = style == LoggerStyle.Error || style == LoggerStyle.Exception;
			Console.ForegroundColor = style switch
			{
				LoggerStyle.Info => ConsoleColor.White,
				LoggerStyle.Important => ConsoleColor.Green,
				LoggerStyle.Warning => ConsoleColor.Yellow,
				LoggerStyle.Error => ConsoleColor.Red,
				LoggerStyle.Exception => ConsoleColor.Magenta,
				_ => ConsoleColor.White
			};

			var stream = error ? Console.Error : Console.Out;
			stream.WriteLine(message);
		}
	}
}
