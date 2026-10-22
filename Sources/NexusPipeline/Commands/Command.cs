using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusPipeline.Commands
{
	public abstract class CommandArgs();

	public abstract class CommandResult
	{
		[CommandResult] public Status Status { get; }

		public CommandResult(Status status)
		{
			Status = status;
		}
	}

	public abstract class Command
	{
		internal abstract Task<CommandResult> Execute(PipelineContext context, CommandArgs? args);
	}

	public abstract class Command<TResult, TArgs> : Command
		where TResult : CommandResult
		where TArgs : CommandArgs
	{
		internal override async Task<CommandResult> Execute(PipelineContext context, CommandArgs? args)
		{
			return await Execute(context, (TArgs?)args);
		}

		protected abstract Task<TResult> Execute(PipelineContext context, TArgs? args);
	}
}
