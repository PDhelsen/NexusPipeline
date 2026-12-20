using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Services.Interfaces;

namespace NexusPipeline.Common.Commands.Git
{
	public class GitCloneArgs : CommandArgs
	{
		[CommandArgument] public string Path { get; init; } = string.Empty;
		[CommandArgument] public string Repository { get; init; } = string.Empty;
	}

	[Command("git.clone")]
	internal class Clone : Command<DefaultResult, GitCloneArgs>
	{
		private readonly IGit _git;

		public Clone(IGit git)
		{
			_git = git;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, GitCloneArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid git arguments or project");
				return new DefaultResult
				{
					Status = NexusPipeline.Misc.Status.NotStarted,
				};
			}

			bool result = await _git.Clone(args.Path, args.Repository, context.GetCancellable());

			return new DefaultResult
			{
				Status = result ? NexusPipeline.Misc.Status.Succeeded : NexusPipeline.Misc.Status.Failed,
			};
		}
	}
}
