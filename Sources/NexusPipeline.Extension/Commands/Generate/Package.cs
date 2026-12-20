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

			await PackageProject(context.Paths, package, context.GetCancelToken());
			await PackageBinaries(context.Paths, package, context.GetCancelToken());

			await PatchConfigs(package, context.GetCancelToken());

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task PackageProject(Paths project, Paths package, CancellationToken cancelToken)
		{
			return Task.WhenAll(
				Utils.CopyDirectory(project.Assets, package.Assets, cancelToken: cancelToken),
				Utils.CopyDirectory(project.Configs, package.Configs, cancelToken: cancelToken),
				Utils.CopyDirectory(project.Libraries, package.Libraries, cancelToken: cancelToken, filter: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexCode)),
				Utils.CopyDirectory(project.Resources, package.Resources, cancelToken: cancelToken),
				Utils.CopyDirectory(project.Scripts, package.Scripts, cancelToken: cancelToken),
				Utils.CopyDirectory(project.Sources, package.Sources, cancelToken: cancelToken, filter: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexCode))
			);
		}

		private Task PackageBinaries(Paths project, Paths package, CancellationToken cancelToken)
		{
			var binaries = Path.Combine(project.Builds, "binaries");
			return Utils.CopyDirectoryContent(binaries, package.Root, cancelToken: cancelToken,
				filterDirectory: p => Regex.IsMatch(Path.GetFileName(p), BinariesRegex),
				filterFile: p => Regex.IsMatch(p, GenerateUtils.DefaultRegexBinaries)
				);
		}

		private async Task PatchConfigs(Paths package, CancellationToken cancelToken)
		{
			Directory.Delete(Path.Combine(package.Configs, "Solution"), true);

			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationUser>(package.Root));
			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationProject>(package.Root));

			var pipelinePath = ConfigurationsRegistry.GetConfigPath<ConfigurationPipeline>(package.Root);
			var pipelineConfig = await File.ReadAllTextAsync(pipelinePath, cancelToken);
			pipelineConfig = pipelineConfig.Replace("builds/artifacts/", "");
			await File.WriteAllTextAsync(pipelinePath, pipelineConfig, cancelToken);
		}
	}
}
