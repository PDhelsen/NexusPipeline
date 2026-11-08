using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusPipeline.Commands.Common
{
	[Command("quit")]
	public class QuitCommand : Command<DefaultResult, EmptyArgs>
	{
		protected override Task<DefaultResult> Execute(PipelineContext context, EmptyArgs? args)
		{
			context.Quit();
			return Task.FromResult(new DefaultResult()
			{
				Status = Status.Succeeded
			});
		}
	}
}
