using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Generate
{
	public class FullArgs : CommandArgs
	{
		[CommandArgument] public bool Cleanup { get; init; } = true;
		[CommandArgument] public string Folders { get; init; } = Projects.Utils.DefaultCleanupFolders;
		[CommandArgument] public string Files { get; init; } = Projects.Utils.DefaultCleanupFiles;
		[CommandArgument] public string Extensions { get; init; } = Projects.Utils.DefaultCleanupExtensions;
		[CommandArgument] public string Ide { get; init; } = Utils.DefaultIde;
		[CommandArgument] public BuildTool Tool { get; init; } = BuildTool.MSBuild;
		[CommandArgument] public BuildConfig Configuration { get; init; } = BuildConfig.Release;
		[CommandArgument] public BuildPlatform Platform { get; init; } = BuildPlatform.AnyCPU;
		[CommandArgument] public bool Deploy { get; init; } = false;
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
				result = await _executor.Execute($"project.cleanup -folder {args.Folders} -files {args.Files} -extensions {args.Extensions}", context.GetCancelToken(), context.GetExecutionToken());
				AggregateAndPropagateResult(context, result);
			}

			result = await _executor.Execute($"generate.solution -ide {args.Ide}", context.GetCancelToken(), context.GetExecutionToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"generate.build -tool {args.Tool} -platform {args.Platform} -configuration {args.Configuration}", context.GetCancelToken(), context.GetExecutionToken());
			AggregateAndPropagateResult(context, result);

			result = await _executor.Execute($"generate.package -platform {args.Platform} -configuration {args.Configuration}", context.GetCancelToken(), context.GetExecutionToken());
			AggregateAndPropagateResult(context, result);

			if (args.Deploy)
			{
				result = await _executor.Execute($"project.deploy", context.GetCancelToken(), context.GetExecutionToken());
				AggregateAndPropagateResult(context, result);
			}

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
