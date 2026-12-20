using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services.Interfaces;

namespace NexusPipeline.Common.Commands.Git
{
	public class GitDiffArgs : CommandArgs
	{
		[CommandArgument] public string Files { get; init; } = string.Empty;
	}

	[Command("git.diff")]
	internal class Diff : Command<DefaultResult, GitDiffArgs>
	{
		private readonly IGit _git;

		public Diff(IGit git)
		{
			_git = git;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, GitDiffArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid git arguments or project");
				return new DefaultResult
				{
					Status = NexusPipeline.Misc.Status.NotStarted,
				};
			}

			string[] files = Parser.ParseCommandArgArray(args.Files);
			bool result = await _git.Diff(context.Project, files, context.GetCancelToken());

			return new DefaultResult
			{
				Status = result ? NexusPipeline.Misc.Status.Succeeded : NexusPipeline.Misc.Status.Failed,
			};
		}
	}
}
