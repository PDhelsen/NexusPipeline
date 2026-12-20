using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Process
{
	public class OpenArgs : CommandArgs
	{
		[CommandArgument] public bool Explorer { get; init; } = false;
		[CommandArgument] public bool Git { get; init; } = false;
		[CommandArgument] public bool VisualStudio { get; init; } = false;
		[CommandArgument] public bool VSCode { get; init; } = false;
	}

	[Command("process.open")]
	public class Open : CommandWorkflow<DefaultResult, OpenArgs>
	{
		public Open(IExecutor executor) : base(executor)
		{
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, OpenArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid editor arguments or no project is selected");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			if (args.Explorer)
			{
				var result = await _executor.Execute($"project.show", context.GetCancelToken(), context.GetExecutionToken());
				AggregateAndPropagateResult(context, result);
			}

			if (args.Git)
			{
				var result = await _executor.Execute($"process.program -command GitGui -arguments \"--working-dir {context.Paths.Root}\"", context.GetCancelToken(), context.GetExecutionToken());
				AggregateAndPropagateResult(context, result);
			}

			if (args.VSCode)
			{
				var result = await _executor.Execute($"process.program -command VSCode -arguments {context.Paths.Root}", context.GetCancelToken(), context.GetExecutionToken());
				AggregateAndPropagateResult(context, result);
			}

			if (args.VisualStudio)
			{
				var result = await _executor.Execute($"process.program -command VisualStudio  -arguments {Path.Combine(context.Paths.Root, $"{context.Project.Name}.sln")}", context.GetCancelToken(), context.GetExecutionToken());
				AggregateAndPropagateResult(context, result);
			}

			return new DefaultResult
			{
				Status = Status.Succeeded
			};
		}
	}
}
