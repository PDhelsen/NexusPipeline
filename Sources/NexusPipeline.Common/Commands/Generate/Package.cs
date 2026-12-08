using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.Text.RegularExpressions;

namespace NexusPipeline.Common.Commands.Generate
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

			var paths = new Paths(context.Project.Root);
			var package = new Paths(Path.Combine(paths.Builds, "package"));
			package.Create(true, false);

			await Task.WhenAll(
				Misc.Utils.CopyDirectory(paths.Assets, package.Assets, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(paths.Configs, package.Configs, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(paths.Libraries, package.Libraries, cancel: context.GetCancellable(), filter: p => Regex.IsMatch(p, Utils.RegexCode)),
				Misc.Utils.CopyDirectory(paths.Resources, package.Resources, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(paths.Scripts, package.Scripts, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(paths.Sources, package.Sources, cancel: context.GetCancellable(), filter: p => Regex.IsMatch(p, Utils.RegexCode)),
				Misc.Utils.CopyDirectory(Path.Combine(paths.Builds, "binaries"), package.Builds, cancel: context.GetCancellable())
			);

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
