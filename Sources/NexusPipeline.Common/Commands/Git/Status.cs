using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services.Interfaces;

namespace NexusPipeline.Common.Commands.Git
{
	public class GitStatusArgs : CommandArgs
	{
		[CommandArgument] public string Files { get; init; } = string.Empty;
	}

	public class GitStatusResult : CommandResult
	{
		[CommandResult] public string Files { get; init; } = string.Empty;
	}

	[Command("git.status")]
	internal class Status : Command<GitStatusResult, GitStatusArgs>
	{
		private readonly IGit _git;

		public Status(IGit git)
		{
			_git = git;
		}

		protected override async Task<GitStatusResult> Execute(ExecutorContext context, GitStatusArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid git arguments or project");
				return new GitStatusResult
				{
					Status = NexusPipeline.Misc.Status.NotStarted,
					Files = string.Empty
				};
			}

			string[] files = Parser.ParseCommandArgArray(args.Files);
			Dictionary<string, GitFileState> states = new Dictionary<string, GitFileState>();
			foreach (var file in files)
			{
				states[file] = GitFileState.Ignored;
			}

			bool result = await _git.Status(context.Project, states, context.GetCancellable());

			return new GitStatusResult
			{
				Status = result ? NexusPipeline.Misc.Status.Succeeded : NexusPipeline.Misc.Status.Failed,
				Files = result ? string.Join(";", states.Select(s => $"{s.Key}={s.Value}")) : string.Empty
			};
		}
	}
}
