using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusCLI.Adapter
{
	public readonly record struct CommandResult(
		string Output,
		int ExitCode,
		bool Terminate
	);

	public class CommandExecutor
	{
		private Pipeline _pipeline;

		public CommandExecutor(Pipeline pipeline)
		{
			_pipeline = pipeline;
		}

		public Task<CommandResult> Execute(string? cmdline, CancellationToken token = default) =>
			Execute(!string.IsNullOrEmpty(cmdline) ?
					cmdline.Split(" ", StringSplitOptions.RemoveEmptyEntries) :
					Array.Empty<string>(),
				token);

		public async Task<CommandResult> Execute(string[] args, CancellationToken token = default)
		{
			PipelineResult result = await _pipeline.Execute(args, token);

			string output = $"Executed: \"{string.Join(" ", args)}\" exited with code {result.ExitCode}.{Environment.NewLine}";
			if (!string.IsNullOrEmpty(result.Message))
			{
				output += $"Message: {result.Message}";
			}

			return new CommandResult(output, result.ExitCode, result.Status >= Status.Quitted);
		}
	}
}
