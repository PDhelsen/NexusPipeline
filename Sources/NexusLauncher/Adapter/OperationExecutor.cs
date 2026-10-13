using NexusPipeline.Pipeline;

namespace NexusLauncher.Adapter
{
	public readonly record struct OperationResult(
		string Output
	);

	public class OperationExecutor
	{
		private Pipeline _pipeline;

		public OperationExecutor(Pipeline pipeline)
		{
			_pipeline = pipeline;
		}

		public Task<OperationResult> Execute(string? cmdline, CancellationToken token = default) =>
			Execute(!string.IsNullOrEmpty(cmdline) ?
					cmdline.Split(" ", StringSplitOptions.RemoveEmptyEntries) :
					Array.Empty<string>(),
				token);

		public async Task<OperationResult> Execute(string[] args, CancellationToken token = default)
		{
			PipelineResult result = await _pipeline.Execute(args, token);

			string output = $"Executed: \"{string.Join(" ", args)}\" exited with code {result.ExitCode}.{Environment.NewLine}";
			if (!string.IsNullOrEmpty(result.Message))
			{
				output += $"Message: {result.Message}{Environment.NewLine}";
			}

			return new OperationResult(output);
		}
	}
}
