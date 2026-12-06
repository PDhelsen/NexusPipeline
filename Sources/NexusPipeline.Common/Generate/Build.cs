using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Generate
{
	public class BuildArgs : CommandArgs
	{
		[CommandArgument] public BuildConfig Configuration { get; init; } = BuildConfig.Release;
		[CommandArgument] public BuildPlatform Platform { get; init; } = BuildPlatform.Any;
	}

	[Command("generate.build")]
	public class Build : Command<DefaultResult, BuildArgs>
	{
		private readonly IProcess _process;

		public Build(IProcess process)
		{
			_process = process;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, BuildArgs? args)
		{
			if (args == null || context.Project == null || !context.User.Programs.TryGetValue("MSBuild", out var program))
			{
				context.RecordMessage("Invalid build arguments or project or msbuild not found");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var paths = new Paths(context.Project.Root);
			ProcessInfo info = new ProcessInfo
			{
				Command = program,
				Arguments = $"{Path.Combine(paths.Root, $"{context.Project.Name}.sln")} /p:Configuration={args.Configuration} /p:Platform={args.Platform}",
				NoWindow = true,
				RedirectOutput = true,
				Wait = true,
			};

			var exitCode = await _process.Execute(info, context);
			var status = StatusExtension.GetRelatedStatus(exitCode);

			return new DefaultResult
			{
				Status = status,
				ExitCode = exitCode
			};
		}
	}
}
