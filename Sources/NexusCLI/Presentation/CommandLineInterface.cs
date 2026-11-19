using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusCLI.Presentation
{
	public class CommandLineInterface : IDisposable
	{
		private readonly IExecutor _executor;
		private readonly IInput _input;
		private readonly ILogger _logger;

		public CommandLineInterface(IExecutor executor, IInput input, ILogger logger)
		{
			_executor = executor;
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

				ExecutorResults result = await _executor.Execute(line, cancellable);
				DisplayResult(line, result);

				_input.ReleaseCancellable();
				if (result.Status.ShouldTerminate())
				{
					return result.ExitCode;
				}
			}
		}

		public async Task<int> Execute(string line)
		{
			ExecutorResults result = await _executor.Execute(line);
			DisplayResult(line, result);

			return result.ExitCode;
		}

		private void DisplayResult(string cmdline, ExecutorResults result)
		{
			_logger.Important($"Executed: {cmdline} exited with {result.Status} (ExitCode: {result.ExitCode})");
			_logger.Important("Output:");
			foreach (var (field, value) in result.Result)
			{
				_logger.Info($"{field}: {value}");
			}
			if (result.Messages.Count > 0)
			{
				_logger.Important("Messages:");
				foreach (var message in result.Messages)
				{
					_logger.Info(message);
				}
			}
			if (result.Files.Count > 0)
			{
				_logger.Important("Files:");
				foreach (var file in result.Files)
				{
					_logger.Info(file);
				}
			}

			_logger.Log(string.Empty, LoggerStyle.Info, false);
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
