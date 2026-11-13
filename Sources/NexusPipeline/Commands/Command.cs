using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusPipeline.Commands
{
	public abstract class CommandArgs();

	public abstract class CommandResult
	{
		[CommandResult] public Status Status { get; init; } = Status.NotStarted;
	}

	public abstract class Command
	{
		internal abstract Task<CommandResult> Execute(PipelineContext context, CommandArgs? args);

		public override string ToString() => GetCommandlet();

		public string GetCommandlet()
			=> GetCommandlet(GetType());
		public static string GetCommandlet<T>() where T : Command
			=> GetCommandlet(typeof(T));
		public static string GetCommandlet(Type type)
			=> Reflection.GetCommandlet(type);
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

	public abstract class CommandWorkflow<TResult, TArgs> : Command<TResult, TArgs>
		where TResult : CommandResult
		where TArgs : CommandArgs
	{
		protected readonly IPipeline _pipeline;

		public CommandWorkflow(IPipeline pipeline)
		{
			_pipeline = pipeline;
		}

		protected void AggregateAndPropagateResult(PipelineContext context, PipelineResult result, bool updateStatus = true)
		{
			AggregateResultData(context, result);
			PropagateResultStatus(context, result, updateStatus);
		}

		protected void AggregateResultData(PipelineContext context, PipelineResult result)
		{
			if (!string.IsNullOrEmpty(result.Message))
			{
				context.RecordMessage(result.Message);
			}

			if (result.Files.Count > 0)
			{
				context.RecordFiles(result.Files);
			}
		}

		protected void PropagateResultStatus(PipelineContext context, PipelineResult result, bool updateStatus)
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
