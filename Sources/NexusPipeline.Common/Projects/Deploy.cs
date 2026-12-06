using NexusPipeline.Commands;
using NexusPipeline.Commands.Common;
using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Projects
{
	[Command("project.deploy")]
	public class Deploy : Command<DefaultResult, EmptyArgs>
	{
		protected override async Task<DefaultResult> Execute(ExecutorContext context, EmptyArgs? args)
		{
			if (context.Project == null)
			{
				context.RecordMessage("Invalid project");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var source = Path.Combine(new Paths(context.Project.Root).Builds, "package");
			var destination = Path.Combine(context.Pipeline.Installs, context.Project.Name);
			await Common.Utils.CopyDirectory(source, destination, cancel: context.GetCancellable());

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
