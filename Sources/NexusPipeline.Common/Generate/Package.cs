using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Utils;
using System.Text.RegularExpressions;

namespace NexusPipeline.Common.Generate
{
	public class PackageArgs : CommandArgs
	{

	}

	[Command("generate.package")]
	public class Package<TResult, TArgs> : Command<TResult, TArgs>
		where TResult : DefaultResult, new()
		where TArgs : PackageArgs, new()
	{
		protected async override Task<TResult> Execute(ExecutorContext context, TArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid packge arguments or project");
				return new TResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var paths = new Paths(context.Project.Root);
			var package = new Paths(Path.Combine(paths.Builds, "package"));
			package.Create(true, false);

			await Task.WhenAll(
				Common.Utils.CopyDirectory(paths.Assets, package.Assets, cancel: context.GetCancellable()),
				Common.Utils.CopyDirectory(paths.Configs, package.Configs, cancel: context.GetCancellable()),
				Common.Utils.CopyDirectory(paths.Libraries, package.Libraries, cancel: context.GetCancellable(), filter: p => Regex.IsMatch(p, Utils.RegexCode)),
				Common.Utils.CopyDirectory(paths.Resources, package.Resources, cancel: context.GetCancellable()),
				Common.Utils.CopyDirectory(paths.Scripts, package.Scripts, cancel: context.GetCancellable()),
				Common.Utils.CopyDirectory(paths.Sources, package.Sources, cancel: context.GetCancellable(), filter: p => Regex.IsMatch(p, Utils.RegexCode)),
				Common.Utils.CopyDirectory(Path.Combine(paths.Builds, "binaries"), package.Builds, cancel: context.GetCancellable())
			);

			return new TResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
