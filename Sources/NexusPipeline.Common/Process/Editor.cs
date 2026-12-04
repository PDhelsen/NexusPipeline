using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Process
{
	public class EngineArgs : CommandArgs
	{
		[CommandArgument] public string Arguments { get; init; } = string.Empty;
	}

	[Command("process.editor")]
	public class Editor : CommandWorkflow<TerminalResult, EngineArgs>
	{
		public Editor(IExecutor executor) : base(executor)
		{
		}

		protected override async Task<TerminalResult> Execute(ExecutorContext context, EngineArgs? args)
		{
			if (string.IsNullOrWhiteSpace(context.Pipeline.Engine))
			{
				context.RecordMessage("Engine install is not found");
				return new TerminalResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var info = new TerminalArgs
			{
				Command = context.Pipeline.Engine,
				Arguments = args?.Arguments ?? string.Empty,
				RedirectOutput = false,
				Wait = false,
			};
			var result = await _executor.Execute<Terminal, TerminalResult, TerminalArgs>(info, context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			return result.Result!;
		}
	}
}
