using NexusPipeline.Common.Commands;
using NexusPipeline.Pipeline;

namespace NexusLauncher.Adapter
{
	public readonly record struct ExecutionResult(
		string Output
	);

	public class OperationExecutor
	{
		private Pipeline _pipeline;

		public OperationExecutor(Pipeline pipeline)
		{
			_pipeline = pipeline;
		}

		public async Task<ExecutionResult> Execute(string? line, CancellationToken token = default)
		{
			PipelineResult<DummyResult> result = await _pipeline.Execute<DummyWorkflow, DummyResult, DummyArgs>(
				new DummyArgs(!string.IsNullOrEmpty(line) ? line : string.Empty, 0), token
			);

			string output = $"Executed: Dummy exited with code {result.ExitCode}.{Environment.NewLine}";
			if (!string.IsNullOrEmpty(result.Message))
			{
				output += $"Message: {result.Message}";
			}

			return new ExecutionResult(output);
		}
	}
}
