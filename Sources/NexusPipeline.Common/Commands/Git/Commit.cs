using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services.Interfaces;

namespace NexusPipeline.Common.Commands.Git
{
	public class GitCommitArgs : CommandArgs
	{
		[CommandArgument] public string Files { get; init; } = string.Empty;
		[CommandArgument] public string Message { get; init; } = string.Empty;
		[CommandArgument] public bool Amend { get; init; } = false;
	}

	[Command("git.commit")]
	internal class Commit : Command<DefaultResult, GitCommitArgs>
	{
		private readonly IGit _git;

		public Commit(IGit git)
		{
			_git = git;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, GitCommitArgs? args)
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
			bool result = await _git.Commit(context.Project, args.Message, files, args.Amend, context.GetCancellable());

			return new DefaultResult
			{
				Status = result ? NexusPipeline.Misc.Status.Succeeded : NexusPipeline.Misc.Status.Failed,
			};
		}
	}
}
