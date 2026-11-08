using NexusPipeline.Pipeline;
using NexusPipeline.Commands;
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
		protected override async Task<DummyResult> Execute(PipelineContext context, DummyArgs? args)
		{
			context.RecordMessage($"Hello World {args?.First}");
			await Task.Delay(args?.Second ?? 1000, context.GetCancellationToken());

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
		public DummyWorkflow(IPipeline pipeline) : base(pipeline)
		{
		}

		protected override async Task<DummyResult> Execute(PipelineContext context, DummyArgs? args)
		{
			var result = await _pipeline.Execute<Dummy, DummyResult, DummyArgs>(args, context.GetCancellationToken());
			AggregateAndPropagateResult(context, result);

			result = await _pipeline.Execute<Dummy, DummyResult, DummyArgs>(args, context.GetCancellationToken());
			AggregateAndPropagateResult(context, result);

			return new DummyResult()
			{
				Status = Status.Succeeded,
				Result = "Command returned successfuly"
			};
		}
	}
}
