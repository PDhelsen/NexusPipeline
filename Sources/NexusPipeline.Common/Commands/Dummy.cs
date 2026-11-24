using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Commands
{
	public class DummyArgs : CommandArgs
	{
		[CommandArgument] public string First { get; init; } = string.Empty;
		[CommandArgument] public int Second { get; init; } = 0; 
	}

	public class DummyResult : CommandResult
	{
		[CommandResult] public string Result { get; init; } = string.Empty;
	}

	[Command("dummy")]
	public class Dummy : Command<DummyResult, DummyArgs>
	{
		protected override async Task<DummyResult> Execute(ExecutorContext context, DummyArgs? args)
		{
			context.RecordMessage($"Hello World {args?.First} from {context.Project?.Root}");
			await Task.Delay(args?.Second ?? 1000, context.GetCancellable());

			return new DummyResult()
			{
				Status = Status.Succeeded,
				Result = "Command returned successfuly"
			};
		}
	}

	[Command("dummyworkflow")]
	public class DummyWorkflow : CommandWorkflow<DummyResult, DummyArgs>
	{
		public DummyWorkflow(IExecutor executor) : base(executor)
		{
		}

		protected override async Task<DummyResult> Execute(ExecutorContext context, DummyArgs? args)
		{
			var result = await _executor.Execute<Dummy, DummyResult, DummyArgs>(args, context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute<Dummy, DummyResult, DummyArgs>(args, context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			return new DummyResult()
			{
				Status = Status.Succeeded,
				Result = "Command returned successfuly"
			};
		}
	}
}
