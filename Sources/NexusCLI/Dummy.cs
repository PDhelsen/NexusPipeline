using NexusPipeline.Commands;
using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusCLI
{
	internal class DummyArgs : CommandArgs
	{
		[CommandArgument] public string First { get; }
		[CommandArgument] public int Second { get; }

		public DummyArgs(string first, int second)
		{
			First = first;
			Second = second;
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
				context.RecordMessage($"Hello from CLI with {args.First} {args.Second}");
			}
			else
			{
				context.RecordMessage($"Hello from CLI");
			}
			await Task.Delay(1000);
			return new DummyResult(Status.Succeeded);
		}
	}
}
