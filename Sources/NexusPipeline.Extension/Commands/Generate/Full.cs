using NexusPipeline.Commands;
using NexusPipeline.Common.Commands.Generate;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Extension.Commands.Generate
{
	[Command("generate.full")]
	public class Full : CommandWorkflow<DefaultResult, EmptyArgs>
	{
		public Full(IExecutor executor) : base(executor)
		{
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, EmptyArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid full arguments or project");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			ExecutorResult result = null!;

			result = await _executor.Execute($"project.cleanup", context.GetCancelToken(), context.GetExecutionToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"generate.solution", context.GetCancelToken(), context.GetExecutionToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"generate.build -tool {BuildTool.DotNet} -platform {BuildPlatform.AnyCPU} -configuration {BuildConfig.Distrib}", context.GetCancelToken(), context.GetExecutionToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"generate.package", context.GetCancelToken(), context.GetExecutionToken());
			AggregateAndPropagateResult(context, result);

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
