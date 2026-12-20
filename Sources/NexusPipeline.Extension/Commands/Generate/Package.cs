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

			await PackageProject(context, package);
			await PackageBinaries(context, package);

			await PatchConfigs(context, package);

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task PackageProject(ExecutorContext context, Paths package)
		{
			return Task.WhenAll(
				Utils.CopyDirectory(context.Paths.Assets, package.Assets, cancelToken: context.GetCancelToken()),
				Utils.CopyDirectory(context.Paths.Configs, package.Configs, cancelToken: context.GetCancelToken()),
				Utils.CopyDirectory(context.Paths.Libraries, package.Libraries, cancelToken: context.GetCancelToken(), filter: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexCode)),
				Utils.CopyDirectory(context.Paths.Resources, package.Resources, cancelToken: context.GetCancelToken()),
				Utils.CopyDirectory(context.Paths.Scripts, package.Scripts, cancelToken: context.GetCancelToken()),
				Utils.CopyDirectory(context.Paths.Sources, package.Sources, cancelToken: context.GetCancelToken(), filter: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexCode))
			);
		}

		private Task PackageBinaries(ExecutorContext context, Paths package)
		{
			var binaries = Path.Combine(context.Paths.Builds, "binaries");
			return Utils.CopyDirectoryContent(binaries, package.Root, cancelToken: context.GetCancelToken(),
				filterDirectory: p => Regex.IsMatch(Path.GetFileName(p), BinariesRegex),
				filterFile: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexBinaries)
				);
		}

		private async Task PatchConfigs(ExecutorContext context, Paths package)
		{
			Directory.Delete(Path.Combine(package.Configs, "Solution"), true);

			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationUser>(package.Root));
			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationProject>(package.Root));

			var pipelinePath = ConfigurationsRegistry.GetConfigPath<ConfigurationPipeline>(package.Root);
			var pipelineConfig = await File.ReadAllTextAsync(pipelinePath, context.GetCancelToken());
			pipelineConfig = pipelineConfig.Replace("builds/artifacts/", "");
			await File.WriteAllTextAsync(pipelinePath, pipelineConfig, context.GetCancelToken());
		}
	}
}
