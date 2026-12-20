using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.Text.RegularExpressions;

namespace NexusPipeline.Common.Commands.Generate
{
	public class PackageArgs : CommandArgs
	{
		[CommandArgument] public BuildPlatform Platform { get; init; } = BuildPlatform.Win64;
		[CommandArgument] public BuildConfig Configuration { get; init; } = BuildConfig.Distrib;
	}

	[Command("generate.package")]
	public class Package : Command<DefaultResult, PackageArgs>
	{
		protected async override Task<DefaultResult> Execute(ExecutorContext context, PackageArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid packge arguments or project");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var package = new Paths(Path.Combine(context.Paths.Builds, "package"));
			package.Create(true, false);

			await PackageProject(context, package);
			await PackageBinaries(context, args, package);

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task PackageProject(ExecutorContext context, Paths package)
		{
			return Task.WhenAll(
				Misc.Utils.CopyDirectory(context.Paths.Assets, package.Assets, cancelToken: context.GetCancelToken()),
				Misc.Utils.CopyDirectory(context.Paths.Configs, package.Configs, cancelToken: context.GetCancelToken()),
				Misc.Utils.CopyDirectory(context.Paths.Libraries, package.Libraries, cancelToken: context.GetCancelToken(), filter: p => Regex.IsMatch(p, Utils.DefaultRegexCode)),
				Misc.Utils.CopyDirectory(context.Paths.Resources, package.Resources, cancelToken: context.GetCancelToken()),
				Misc.Utils.CopyDirectory(context.Paths.Scripts, package.Scripts, cancelToken: context.GetCancelToken()),
				Misc.Utils.CopyDirectory(context.Paths.Sources, package.Sources, cancelToken: context.GetCancelToken(), filter: p => Regex.IsMatch(p, Utils.DefaultRegexCode))
			);
		}

		private Task PackageBinaries(ExecutorContext context, PackageArgs args, Paths package)
		{
			var folder = Utils.BuildName(context.Project!.Name, args.Platform, args.Configuration);
			var binaries = Path.Combine(context.Paths.Builds, "binaries");
			return Misc.Utils.CopyDirectoryContent(binaries, package.Root, cancelToken: context.GetCancelToken(),
				filterDirectory: p => Path.GetFileName(p) == folder,
				filterFile: p => Regex.IsMatch(p, Utils.DefaultRegexBinaries)
				);
		}
	}
}
