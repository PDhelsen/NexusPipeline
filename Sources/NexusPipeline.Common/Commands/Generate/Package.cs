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

			await PackageProject(context.Paths, package, context.GetCancellable());
			await PackageBinaries(context.Paths, package, context.GetCancellable(), context.Project.Name, args.Platform, args.Configuration);

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task PackageProject(Paths project, Paths package, CancellationToken cancel)
		{
			return Task.WhenAll(
				Misc.Utils.CopyDirectory(project.Assets, package.Assets, cancel: cancel),
				Misc.Utils.CopyDirectory(project.Configs, package.Configs, cancel: cancel),
				Misc.Utils.CopyDirectory(project.Libraries, package.Libraries, cancel: cancel, filter: p => Regex.IsMatch(p, Utils.DefaultRegexCode)),
				Misc.Utils.CopyDirectory(project.Resources, package.Resources, cancel: cancel),
				Misc.Utils.CopyDirectory(project.Scripts, package.Scripts, cancel: cancel),
				Misc.Utils.CopyDirectory(project.Sources, package.Sources, cancel: cancel, filter: p => Regex.IsMatch(p, Utils.DefaultRegexCode))
			);
		}

		private Task PackageBinaries(Paths project, Paths package, CancellationToken cancel, string name, BuildPlatform platform, BuildConfig config)
		{
			var folder = Utils.BuildName(name, platform, config);
			var binaries = Path.Combine(project.Builds, "binaries");
			return Misc.Utils.CopyDirectoryContent(binaries, package.Root, cancel: cancel,
				filterDirectory: p => Path.GetFileName(p) == folder,
				filterFile: p => Regex.IsMatch(p, Utils.DefaultRegexBinaries)
				);
		}
	}
}
