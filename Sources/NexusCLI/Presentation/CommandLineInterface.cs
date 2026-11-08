using NexusCLI.Adapter;
using NexusPipeline.Services.Common;

namespace NexusCLI.Presentation
{
	public class CommandLineInterface
	{
		private readonly CommandExecutor _executor;
		private readonly IInput _input;
		private readonly ILogger _logger;

		public CommandLineInterface(CommandExecutor executor, IInput input, ILogger logger)
		{
			_executor = executor;
			_input = input;
			_logger = logger;
		}

		public async Task<int> Run()
		{
			while (true)
			{
				_logger.Info("Enter a command:");

				var token = _input.CreateCancellable();
				var line = await _input.GetInput();

				_logger.Print(string.Empty, LoggerStyle.Info, false);

				ExecutionResult result = await _executor.Execute(line, token);
				HandleResult(line, result);

				if (result.Terminate)
				{
					return result.ExitCode;
				}
			}
		}

		public async Task<int> Execute(string line)
		{
			var token = _input.CreateCancellable();

			ExecutionResult result = await _executor.Execute(line, token);
			HandleResult(line, result);

			return result.ExitCode;
		}

		private void HandleResult(string line, ExecutionResult result)
		{
			_logger.Important($"Executed: {line} exited with {result.ExitCode} (Terminate: {result.Terminate})");
			_logger.Important("Output:");
			_logger.Info(result.Output);
			if (!string.IsNullOrEmpty(result.Message))
			{
				_logger.Important("Message:");
				_logger.Info(result.Message);
			}
			if (!string.IsNullOrEmpty(result.Files))
			{
				_logger.Important("Files:");
				_logger.Info(result.Files);
			}

			_logger.Print(string.Empty, LoggerStyle.Info, false);
		}
	}
}
