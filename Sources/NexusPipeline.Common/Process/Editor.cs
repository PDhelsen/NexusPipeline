using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Process
{
	public class EngineArgs : CommandArgs
	{
		[CommandArgument] public string Arguments { get; init; } = string.Empty;
	}

	[Command("process.editor")]
	public class Editor : Command<DefaultResult, EngineArgs>
	{
		private readonly IProcess _process;

		public Editor(IProcess process)
		{
			_process = process;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, EngineArgs? args)
		{
			if (args == null || string.IsNullOrWhiteSpace(context.Pipeline.Engine))
			{
				context.RecordMessage("Invalid editor arguments or the engine install is not found");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			ProcessInfo info = new ProcessInfo
			{
				Command = context.Pipeline.Engine,
				Arguments = args.Arguments,
				WorkingDir = string.Empty,
				Environment = string.Empty,
				NoWindow = false,
				RedirectOutput = false,
				Wait = false,
			};

			var exitCode = await _process.Execute(info, context);
			var status = StatusExtension.GetRelatedStatus(exitCode);

			return new DefaultResult
			{
				Status = status,
				ExitCode = exitCode
			};
		}
	}
}
