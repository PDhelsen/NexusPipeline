using NexusPipeline.Runner;
using NexusPipeline.Utils;

namespace NexusPipeline.Commands.Common
{
	[Command("quit")]
	public class QuitCommand : Command<DefaultResult, EmptyArgs>
	{
		protected override Task<DefaultResult> Execute(RunnerContext context, EmptyArgs? args)
		{
			context.Quit();
			return Task.FromResult(new DefaultResult()
			{
				Status = Status.Succeeded
			});
		}
	}
}
