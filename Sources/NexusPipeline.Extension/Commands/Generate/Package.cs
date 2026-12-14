using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.Text.RegularExpressions;

namespace NexusPipeline.Extension.Commands.Generate
{
	[Command("generate.package")]
	public class Package : Command<DefaultResult, EmptyArgs>
	{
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

			await Task.WhenAll(
				Common.Misc.Utils.CopyDirectory(context.Paths.Assets, package.Assets, cancel: context.GetCancellable()),
				Common.Misc.Utils.CopyDirectory(context.Paths.Configs, package.Configs, cancel: context.GetCancellable()),
				Common.Misc.Utils.CopyDirectory(context.Paths.Scripts, package.Scripts, cancel: context.GetCancellable()),
				Common.Misc.Utils.CopyDirectory(context.Paths.Sources, package.Sources, cancel: context.GetCancellable(), filter: p => Regex.IsMatch(p, Common.Commands.Generate.Utils.DefaultRegexCode))
			);

			await PackageBinaries(Path.Combine(context.Paths.Builds, "binaries"), package.Root, context.GetCancellable());
			await PackagePipelineConfigs(package.Root);

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task PackageBinaries(string binaries, string root, CancellationToken cancel)
		{
			return Common.Misc.Utils.CopyDirectoryContent(binaries, root, cancel: cancel,
				filterDirectory: (string path) =>
				{
					string name = Path.GetFileName(path);
					if (name.Contains("NexusPipeline.Extension")) return false;
					return Common.Commands.Generate.Utils.Match(name, Common.Commands.Generate.BuildConfig.Distrib);
				},
				filterFile: (string path) =>
				{
					string name = Path.GetFileName(path);
					return Regex.IsMatch(Path.GetFileName(name), Common.Commands.Generate.Utils.DefaultRegexBinaries);
				});
		}

		private async Task PackagePipelineConfigs(string root)
		{
			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationUser>(root));
			File.Delete(ConfigurationsRegistry.GetConfigPath<ConfigurationProject>(root));

			var pipelinePath = ConfigurationsRegistry.GetConfigPath<ConfigurationPipeline>(root);
			var pipelineConfig = await File.ReadAllTextAsync(pipelinePath);
			pipelineConfig = pipelineConfig.Replace("builds/artifacts/", "");
			await File.WriteAllTextAsync(pipelinePath, pipelineConfig);
		}
	}
}
