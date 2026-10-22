using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusPipeline.Commands.Commands
{
	public class QuitArgs() : CommandArgs;
	public class QuitResult : CommandResult
	{
		public QuitResult(Status status) : base(status) { }
	}

	[Command("quit")]
	public class Quit : Command<QuitResult, QuitArgs>
	{
		public override Task<QuitResult> Execute(PipelineContext context, QuitArgs? args)
		{
			context.Quit();
			return Task.FromResult(new QuitResult(Status.Succeeded));
		}
	}
}
