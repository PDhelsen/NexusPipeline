using NexusPipeline.Commands;
using NexusPipeline.Common.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Extension
{
	[Command("dummy")]
	public class Dummy : Common.Commands.Dummy
	{
		protected override async Task<DummyResult> Execute(ExecutorContext context, DummyArgs? args)
		{
			context.RecordMessage($"Hello World (Overriden) {args?.First}");
			await Task.Delay(args?.Second ?? 1000, context.GetCancellable());

			return new DummyResult()
			{
				Status = Status.Succeeded,
				Result = "Command returned successfuly"
			};
		}
	}
}
