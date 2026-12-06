using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Generate
{
	public class FullArgs : CommandArgs
	{
		[CommandArgument] public bool Cleanup { get; init; } = true;
		[CommandArgument] public bool Deploy { get; init; } = false;
		[CommandArgument] public BuildConfig Configuration { get; init; } = BuildConfig.Release;
		[CommandArgument] public BuildPlatform Platform { get; init; } = BuildPlatform.Any;
	}

	[Command("generate.full")]
	public class Full : CommandWorkflow<DefaultResult, FullArgs>
	{
		public Full(IExecutor executor) : base(executor)
		{
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, FullArgs? args)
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

			if (args.Cleanup)
			{
				result = await _executor.Execute("project.cleanup", context.GetCancellable(), context.GetToken());
				AggregateAndPropagateResult(context, result);
			}

			result = await _executor.Execute($"generate.solution", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);
			if (result.Status == Status.Failed)
			{
				context.Quit();
			}

			result = await _executor.Execute($"generate.build -configuration {args.Configuration} -platform {args.Platform}", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);
			if (result.Status == Status.Failed)
			{
				context.Quit();
			}

			result = await _executor.Execute($"generate.package", context.GetCancellable(), context.GetToken());
			AggregateAndPropagateResult(context, result);
			if (result.Status == Status.Failed)
			{
				context.Quit();
			}

			if (args.Deploy)
			{
				result = await _executor.Execute($"project.deploy", context.GetCancellable(), context.GetToken());
				AggregateAndPropagateResult(context, result);
				if (result.Status == Status.Failed)
				{
					context.Quit();
				}
			}

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
