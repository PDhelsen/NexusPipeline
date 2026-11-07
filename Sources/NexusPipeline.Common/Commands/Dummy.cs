using NexusPipeline.Pipeline;
using NexusPipeline.Commands;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Commands
{
	public class DummyArgs : CommandArgs
	{
		[CommandArgument] public string First { get; }
		[CommandArgument] public int Second { get; }

		public DummyArgs(string first, int second)
		{
			First = first;
			Second = second;
		}
	}

	public class DummyResult : CommandResult
	{
		public DummyResult(Status status) : base(status)
		{
		}
	}

	[Command("dummy")]
	public class Dummy : Command<DummyResult, DummyArgs>
	{
		protected override async Task<DummyResult> Execute(PipelineContext context, DummyArgs? args)
		{
			if (args != null)
			{
				context.RecordMessage($"Hello with {args.First} {args.Second}");
			}
			else
			{
				context.RecordMessage($"Hello World");
			}

			await Task.Delay(1000);
			return new DummyResult(Status.Succeeded);
		}
	}

	[Command("dummyworkflow")]
	public class DummyWorkflow : CommandWorkflow<DummyResult, DummyArgs>
	{
		public DummyWorkflow(IPipeline pipeline) : base(pipeline)
		{
		}

		protected override async Task<DummyResult> Execute(PipelineContext context, DummyArgs? args)
		{
			var result = await _pipeline.Execute<Dummy, DummyResult, DummyArgs>(args, context.GetCancellationToken());
			AggregateAndPropagateResult(context, result);

			result = await _pipeline.Execute<Dummy, DummyResult, DummyArgs>(args, context.GetCancellationToken());
			AggregateAndPropagateResult(context, result);

			return new DummyResult(Status.Succeeded);
		}
	}
}
