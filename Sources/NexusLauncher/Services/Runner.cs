using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Commands;
using NexusPipeline.Common.Commands;
using NexusPipeline.Pipeline;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;

namespace NexusLauncher.Services
{
	[Service(ServiceLifetime.Singleton)]
	public class Runner
	{
		public event Action? OnRun;

		private readonly IPipeline _pipeline;
		private readonly IInput _input;
		private readonly ILogger _logger;

		public string Running { get; private set { field = value; OnRun?.Invoke(); } } = string.Empty;
		public bool IsRunning => Running != string.Empty;

		public Runner(IPipeline pipeline, IInput input, ILogger logger)
		{
			_pipeline = pipeline;
			_input = input;
			_logger = logger;
		}

		public async void Execute(CancellationToken cancellable = default)
		{
			Running = Command.GetCommandlet<Dummy>();
			if (cancellable == default)
			{
				cancellable = _input.CreateCancellable();
			}

			DummyArgs args = new DummyArgs { First = "Hardcoded text", Second = 1000 };
			PipelineResult<DummyResult> result = await _pipeline.Execute<DummyWorkflow, DummyResult, DummyArgs>(args, cancellable);
			string output = result.GetResult()?.Result ?? string.Empty;

			HandleResult(Running, output, result);

			_input.ReleaseCancellable();
			Running = string.Empty;
		}

		public void Cancel()
		{
			_input.Cancel();
		}

		private void HandleResult(string input, string output, PipelineResult result)
		{
			_logger.Important($"Executed: {input} exited with {result.Status} (ExitCode: {result.ExitCode})");
			_logger.Important("Output:");
			_logger.Info(output);
			if (!string.IsNullOrEmpty(result.Message))
			{
				_logger.Important("Message:");
				_logger.Info(result.Message);
			}
			if (result.Files.Count > 0)
			{
				_logger.Important("Files:");
				_logger.Info(string.Join(Environment.NewLine, result.Files));
			}

			_logger.Log(string.Empty, LoggerStyle.Info, false);
		}
	}
}
