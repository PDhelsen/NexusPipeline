using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Utils;
using System.Text.RegularExpressions;

namespace NexusPipeline.Common.Generate
{
	public class PostBuildArgs : CommandArgs
	{
		[CommandArgument] public string Name { get; init; } = "";
		[CommandArgument] public string Configuration { get; init; } = "";
		[CommandArgument] public string Platform { get; init; } = "";
		[CommandArgument] public string Filter { get; init; } = Utils.RegexBinaries;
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

			var paths = new Paths(context.Project.Root);
			var binaries = Path.Combine(paths.Builds, "binaries", Utils.BuildName(args.Name, args.Configuration, args.Platform));
			var artifacts = Path.Combine(paths.Builds, "artifacts");

			await Common.Utils.CopyDirectory(binaries, artifacts, filter: p => Regex.IsMatch(p, args.Filter), cancel: context.GetCancellable());

			return new DefaultResult
			{
				Status = Status.Succeeded
			};
		}
	}
}
