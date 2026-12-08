using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Commands
{
	[Command("quit")]
	public sealed class QuitCommand : Command<DefaultResult, EmptyArgs>
	{
		protected override Task<DefaultResult> Execute(ExecutorContext context, EmptyArgs? args)
		{
			context.Quit();
			return Task.FromResult(new DefaultResult()
			{
				Status = Status.Succeeded
			});
		}
	}
}
