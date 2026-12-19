using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusPipeline.Common.Commands.Process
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
			var engine = Path.Combine(context.Pipeline.Installs, "NexusEngine", "NexusEditor.exe");
			if (args == null || !Path.Exists(engine))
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
				Command = engine,
				Arguments = args.Arguments,
				WorkingDir = string.Empty,
				Environment = string.Empty,
				NoWindow = false,
				Wait = false,
				RedirectOutput = false,
			};

			var result = await _process.Execute(info, context.Project, context.GetCancellable());
			var status = result.ExitCode.GetRelatedStatus();

			return new DefaultResult
			{
				Status = status,
				ExitCode = result.ExitCode
			};
		}
	}
}
