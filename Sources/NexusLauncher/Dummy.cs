using NexusPipeline.Commands;
using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusLauncher
{
	internal class DummyArgs : CommandArgs
	{
		[CommandArgument] public string? Args { get; }

		public DummyArgs(string? args)
		{
			Args = args;
		}
	}

	internal class DummyResult : CommandResult
	{
		public DummyResult(Status status) : base(status)
		{
		}
	}

	[Command("dummy")]
	internal class Dummy : Command<DummyResult, DummyArgs>
	{
		protected override async Task<DummyResult> Execute(PipelineContext context, DummyArgs? args)
		{
			if (args != null)
			{
				context.RecordMessage($"Hello from Launcher with args {args.Args}");
			}
			else
			{
				context.RecordMessage($"Hello from Launcher");
			}
			await Task.Delay(1000);
			return new DummyResult(Status.Succeeded);
		}
	}

	[Command("dummyworkflow")]
	internal class DummyWorkflow : CommandWorkflow<DummyResult, DummyArgs>
	{
		public DummyWorkflow(Pipeline pipeline) : base(pipeline)
		{
		}

		protected override async Task<DummyResult> Execute(PipelineContext context, DummyArgs? args)
		{
			var result = await _pipeline.Execute<Dummy, DummyResult, DummyArgs>(args, context.Token);
			AggregateAndPropagateResult(context, result);

			result = await _pipeline.Execute<Dummy, DummyResult, DummyArgs>(args, context.Token);
			AggregateAndPropagateResult(context, result);

			return new DummyResult(Status.Succeeded);
		}
	}
}
