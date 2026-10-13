using NexusPipeline.Uitls;

namespace NexusPipeline.Pipeline
{
	public enum PipelineStatus
	{
		Succeeded, Failed, Cancelled
	}

	public readonly record struct PipelineResult(
		PipelineStatus Status = PipelineStatus.Succeeded,
		int ExitCode = Constants.ExitCodeSuccess,
		bool Terminate = false,
		string? Message = null
	);

	public class Pipeline
	{
		public async Task<PipelineResult> Execute(string[] args, CancellationToken token = default)
		{
			try
			{
				token.ThrowIfCancellationRequested();
				if (string.Join(" ", args) == "exit")
				{
					throw new QuitException();
				}

				await Task.Delay(1000, token);

				return new PipelineResult(PipelineStatus.Succeeded);
			}
			catch (QuitException exception)
			{
				PipelineStatus status = exception.ExitCode == Constants.ExitCodeSuccess ?
					PipelineStatus.Succeeded : PipelineStatus.Failed;
				return new PipelineResult(status, exception.ExitCode, true, exception.Message);
			}
			catch (OperationCanceledException exception)
			{
				return new PipelineResult(PipelineStatus.Cancelled, Constants.ExitCodeCancel, true, exception.Message);
			}
			catch (Exception exception)
			{
				return new PipelineResult(PipelineStatus.Failed, Constants.ExitCodeError, true, exception.ToString());
			}
		}
	}
}
