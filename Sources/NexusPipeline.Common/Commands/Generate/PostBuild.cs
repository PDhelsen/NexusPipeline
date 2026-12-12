using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace NexusPipeline.Common.Commands.Generate
{
	public class PostBuildArgs : CommandArgs
	{
		[CommandArgument] public string Name { get; init; } = "";
		[CommandArgument] public BuildPlatform Platform { get; init; } = BuildPlatform.AnyCPU;
		[CommandArgument] public BuildConfig Configuration { get; init; } = BuildConfig.Release;
		[CommandArgument] public string Dependencies { get; init; } = string.Empty;
		[CommandArgument] public string Filters { get; init; } = Utils.DefaultRegexBinaries;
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

			var binaries = Path.Combine(context.Paths.Builds, "binaries", Utils.BuildName(args.Name, args.Platform, args.Configuration));
			var artifacts = Path.Combine(context.Paths.Builds, "artifacts");
			await Misc.Utils.CopyDirectory(binaries, artifacts, filter: p => Regex.IsMatch(p, args.Filters), cancel: context.GetCancellable());

			bool missing = false;
			var dependencies = Parser.ParseCommandArgArray(args.Dependencies);
			foreach (var dependency in dependencies)
			{
				var install = Path.Combine(context.Pipeline.Installs, dependency, "Builds");
				var dep = Utils.FindDependency(install, dependency, args.Platform, args.Configuration);

				if (!string.IsNullOrEmpty(dep))
				{
					await Misc.Utils.CopyDirectory(dep, artifacts, filter: p => Regex.IsMatch(p, args.Filters), cancel: context.GetCancellable());
				}
				else
				{
					context.RecordMessage($"Failed to resolve {dependency}");
					missing = true;
				}
			}

			return new DefaultResult
			{
				Status = !missing ? Status.Succeeded : Status.SucceededWithError
			};
		}
	}
}
