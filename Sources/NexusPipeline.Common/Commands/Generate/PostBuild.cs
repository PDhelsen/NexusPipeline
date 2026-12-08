using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.Text.RegularExpressions;

namespace NexusPipeline.Common.Commands.Generate
{
	public class PostBuildArgs : CommandArgs
	{
		[CommandArgument] public string Name { get; init; } = "";
		[CommandArgument] public BuildConfig Configuration { get; init; } = BuildConfig.Release;
		[CommandArgument] public BuildPlatform Platform { get; init; } = BuildPlatform.Any;
		[CommandArgument] public string Filter { get; init; } = Utils.DefaultRegexBinaries;
	}

	[Command("generate.postbuild")]
	public class PostBuild : Command<DefaultResult, PostBuildArgs>
	{
		protected override async Task<DefaultResult> Execute(ExecutorContext context, PostBuildArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid postbuild arguments or project");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var binaries = Path.Combine(context.Paths.Builds, "binaries", Utils.BuildName(args.Name, args.Configuration, args.Platform));
			var artifacts = Path.Combine(context.Paths.Builds, "artifacts");

			await Misc.Utils.CopyDirectory(binaries, artifacts, filter: p => Regex.IsMatch(p, args.Filter), cancel: context.GetCancellable());

			return new DefaultResult
			{
				Status = Status.Succeeded
			};
		}
	}
}
