using NexusPipeline.Commands;
using NexusPipeline.Execution;
using NexusPipeline.Misc;

namespace NexusPipeline.Common.Commands.Projects
{
	public class DeployArgs : CommandArgs
	{
		[CommandArgument] public string Path { get; init; } = string.Empty;
		[CommandArgument] public string AddToEnv { get; init; } = string.Empty;
		[CommandArgument] public bool AddToPath { get; init; } = false;
	}

	[Command("project.deploy")]
	public class Deploy : Command<DefaultResult, DeployArgs>
	{
		protected override async Task<DefaultResult> Execute(ExecutorContext context, DeployArgs? args)
		{
			if (args == null || context.Project == null)
			{
				context.RecordMessage("Invalid project arguments or project");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			var source = Path.Combine(context.Paths.Builds, "package");
			var destination = !string.IsNullOrWhiteSpace(args.Path) ?
				args.Path :
				Path.Combine(context.Pipeline.Installs, context.Project.Name);
			await Misc.Utils.CopyDirectory(source, destination, cancelToken: context.GetCancelToken());

			if (!string.IsNullOrWhiteSpace(args.AddToEnv))
			{
				Misc.Utils.AddToEnv(args.AddToEnv, args.Path);
			}
			if (args.AddToPath)
			{
				Misc.Utils.AddToPath(args.Path);
			}

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}
	}
}
