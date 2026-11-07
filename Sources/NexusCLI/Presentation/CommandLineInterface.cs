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

				var token = _input.GetCancellable();
				var input = _input.GetParseableInput();

				ExecutionResult result = await _executor.Execute(input, token);
				HandleResult(result);

				if (result.Terminate)
				{
					return result.ExitCode;
				}
			}
		}

		public async Task<int> Execute(string[] args)
		{
			var token = _input.GetCancellable();

			ExecutionResult result = await _executor.Execute(args, token);
			HandleResult(result);

			return result.ExitCode;
		}

		private void HandleResult(ExecutionResult result)
		{
			_logger.Info(result.Output);
		}
	}
}
