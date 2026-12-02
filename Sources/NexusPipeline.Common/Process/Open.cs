using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Utils;
using static NexusPipeline.Utils.Parser;

namespace NexusPipeline.Common.Process
{
	[Command("process.open")]
	public class Open : CommandWorkflow<DefaultResult, EmptyArgs>
	{
		public Open(IExecutor executor) : base(executor)
		{
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, EmptyArgs? args)
		{
			if (context.Project == null)
			{
				context.RecordMessage("No project is selected");
				return new DefaultResult
				{
					Status = Status.NotStarted
				};
			}

			var info = new ProgramArgs { Command = "GitGui", Arguments = $"--working-dir {context.Project.Root}" };
			var result = await _executor.Execute<Program, TerminalResult, ProgramArgs>(info, context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			info = new ProgramArgs { Command = "VSCode", Arguments = context.Project.Root };
			result = await _executor.Execute<Program, TerminalResult, ProgramArgs>(info, context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			info = new ProgramArgs { Command = "VisualStudio", Arguments = Path.Combine(context.Project.Root, $"{context.Project.Name}.sln") };
			result = await _executor.Execute<Program, TerminalResult, ProgramArgs>(info, context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			return new DefaultResult
			{
				Status = Status.Succeeded
			};
		}
	}
}
