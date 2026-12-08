using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Process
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

			var result = await _executor.Execute($"project.show", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"process.program -command GitGui -arguments \"--working-dir {context.Paths.Root}\"", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"process.program -command VSCode -arguments {context.Paths.Root}", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"process.program -command VisualStudio  -arguments {Path.Combine(context.Paths.Root, $"{context.Project.Name}.sln")}", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);

			return new DefaultResult
			{
				Status = Status.Succeeded
			};
		}
	}
}
