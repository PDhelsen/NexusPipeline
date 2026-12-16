using NexusPipeline.Commands;
using NexusPipeline.Common.Commands.Generate;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.Text.RegularExpressions;
using GenerateUtils = NexusPipeline.Common.Commands.Generate.Utils;
using Utils = NexusPipeline.Common.Misc.Utils;

namespace NexusPipeline.Extension.Commands.Generate
{
	[Command("generate.package")]
	public class Package : Command<DefaultResult, EmptyArgs>
	{
		private static readonly string BinariesRegex = $@"^.+_{BuildPlatform.AnyCPU}_{BuildConfig.Distrib}$";

		protected async override Task<DefaultResult> Execute(ExecutorContext context, EmptyArgs? args)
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
			await PackageBinaries(context.Paths, package, context.GetCancellable());

			await PatchConfigs(package, context.GetCancellable());

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task PackageProject(Paths project, Paths package, CancellationToken cancel)
		{
			return Task.WhenAll(
				Utils.CopyDirectory(project.Assets, package.Assets, cancel: cancel),
				Utils.CopyDirectory(project.Configs, package.Configs, cancel: cancel),
				Utils.CopyDirectory(project.Libraries, package.Libraries, cancel: cancel, filter: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexCode)),
				Utils.CopyDirectory(project.Resources, package.Resources, cancel: cancel),
				Utils.CopyDirectory(project.Scripts, package.Scripts, cancel: cancel),
				Utils.CopyDirectory(project.Sources, package.Sources, cancel: cancel, filter: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexCode))
			);
		}

		private Task PackageBinaries(Paths project, Paths package, CancellationToken cancel)
		{
			var binaries = Path.Combine(project.Builds, "binaries");
			return Utils.CopyDirectoryContent(binaries, package.Root, cancel: cancel,
				filterDirectory: p => Regex.IsMatch(Path.GetFileName(p), BinariesRegex),
				filterFile: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexBinaries)
				);
		}

		private async Task PatchConfigs(Paths package, CancellationToken cancel)
		{
			Directory.Delete(Path.Combine(package.Configs, "Solution"), true);

			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationUser>(package.Root));
			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationProject>(package.Root));

			var pipelinePath = ConfigurationsRegistry.GetConfigPath<ConfigurationPipeline>(package.Root);
			var pipelineConfig = await File.ReadAllTextAsync(pipelinePath, cancel);
			pipelineConfig = pipelineConfig.Replace("builds/artifacts/", "");
			await File.WriteAllTextAsync(pipelinePath, pipelineConfig, cancel);
		}
	}
}
