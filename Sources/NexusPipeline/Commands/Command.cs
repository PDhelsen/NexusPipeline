using NexusPipeline.Execution;
using NexusPipeline.Utils;

namespace NexusPipeline.Commands
{
	public abstract class CommandArgs();

	public abstract class CommandResult
	{
		[CommandResult] public Status Status { get; init; } = Status.NotStarted;
		[CommandResult] public int ExitCode { get; init; } = Utils.ExitCode.Success;
	}

	public abstract class Command
	{
		internal abstract Task<CommandResult> Execute(ExecutorContext context, CommandArgs? args);
	}

	public abstract class Command<TResult, TArgs> : Command
		where TResult : CommandResult
		where TArgs : CommandArgs
	{
		internal override async Task<CommandResult> Execute(ExecutorContext context, CommandArgs? args)
		{
			return await Execute(context, (TArgs?)args);
		}

		protected abstract Task<TResult> Execute(ExecutorContext context, TArgs? args);
	}

	public abstract class CommandWorkflow<TResult, TArgs> : Command<TResult, TArgs>
		where TResult : CommandResult
		where TArgs : CommandArgs
	{
		protected readonly IExecutor _executor;

		public CommandWorkflow(IExecutor executor)
		{
			_executor = executor;
		}

		protected void AggregateAndPropagateResult(ExecutorContext context, ExecutorResult result, bool updateStatus = true)
		{
			AggregateResultData(context, result);
			PropagateResultStatus(context, result, updateStatus);
		}

		protected void AggregateResultData(ExecutorContext context, ExecutorResult result)
		{
			if (result.Messages.Count > 0)
			{
				context.RecordMessages(result.Messages);
			}

			if (result.Files.Count > 0)
			{
				context.RecordFiles(result.Files);
			}
		}

		protected void PropagateResultStatus(ExecutorContext context, ExecutorResult result, bool updateStatus)
		{
			switch (result.Status)
			{
				case Status.Quitted:
					context.Quit(result.ExitCode);
					break;

				case Status.Cancelled:
					context.CheckCancellable();
					break;

				case Status.NotStarted:
				case Status.Succeeded:
				case Status.SucceededWithError:
				case Status.Failed:
					if (updateStatus)
					{
						context.UpdateStatus(result.Status, result.ExitCode);
					}
					break;
			}
		}
	}
}
