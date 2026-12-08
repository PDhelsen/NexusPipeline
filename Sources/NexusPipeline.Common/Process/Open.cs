using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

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
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var result = await _executor.Execute($"process.program -command GitGui -arguments \"--working-dir {context.Project.Root}\"", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"process.program -command VSCode -arguments {context.Project.Root}", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"process.program -command VisualStudio  -arguments {Path.Combine(context.Project.Root, $"{context.Project.Name}.sln")}", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			return new DefaultResult
			{
				Status = Status.Succeeded
			};
		}
	}
}
