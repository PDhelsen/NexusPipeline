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

			var package = new Paths(Path.Combine(context.Paths.Builds, "package"));
			package.Create(true, false);

			await Task.WhenAll(
				Misc.Utils.CopyDirectory(context.Paths.Assets, package.Assets, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(context.Paths.Configs, package.Configs, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(context.Paths.Libraries, package.Libraries, cancel: context.GetCancellable(), filter: p => Regex.IsMatch(p, Utils.DefaultRegexCode)),
				Misc.Utils.CopyDirectory(context.Paths.Resources, package.Resources, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(context.Paths.Scripts, package.Scripts, cancel: context.GetCancellable()),
				Misc.Utils.CopyDirectory(context.Paths.Sources, package.Sources, cancel: context.GetCancellable(), filter: p => Regex.IsMatch(p, Utils.DefaultRegexCode)),
				Misc.Utils.CopyDirectory(Path.Combine(context.Paths.Builds, "binaries"), package.Builds, cancel: context.GetCancellable())
			);

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
