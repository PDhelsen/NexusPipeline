using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services.Interfaces;

namespace NexusPipeline.Common.Commands.Git
{
	public class GitResetArgs : CommandArgs
	{
		[CommandArgument] public string Files { get; init; } = string.Empty;
	}

	[Command("git.reset")]
	internal class Reset : Command<DefaultResult, GitResetArgs>
	{
		private readonly IGit _git;

		public Reset(IGit git)
		{
			_git = git;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, GitResetArgs? args)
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
			bool result = await _git.Reset(context.Project, files, context.GetCancellable());

			return new DefaultResult
			{
				Status = result ? NexusPipeline.Misc.Status.Succeeded : NexusPipeline.Misc.Status.Failed,
			};
		}
	}
}
