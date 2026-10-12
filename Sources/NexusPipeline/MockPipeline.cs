namespace NexusPipeline
{
	internal sealed class QuitException : Exception
	{
		public int ExitCode { get; }

		public QuitException(int exitCode = MockPipeline.ExitCodeSuccess, string? message = "Pipeline has been requested to quit.")
			: base (message)
		{
			ExitCode = exitCode;
		}
	}

	public enum PipelineStatus
	{
		Succeeded, Failed, Cancelled
	}

	public readonly record struct PipelineResult(
		PipelineStatus Status,
		int ExitCode = MockPipeline.ExitCodeSuccess,
		bool Terminate = false,
		string? Message = null
	);

	public static class MockPipeline
	{
		public const int ExitCodeSuccess = 0;
		public const int ExitCodeError = -1;
		public const int ExitCodeCancel = 130;

		public static async Task<PipelineResult> Execute(string[] args, CancellationToken token = default)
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
				PipelineStatus status = exception.ExitCode == ExitCodeSuccess ? PipelineStatus.Succeeded : PipelineStatus.Failed;
				return new PipelineResult(status, exception.ExitCode, true, exception.Message);
			}
			catch (OperationCanceledException exception)
			{
				return new PipelineResult(PipelineStatus.Cancelled, ExitCodeCancel, true, exception.Message);
			}
			catch (Exception exception)
			{
				return new PipelineResult(PipelineStatus.Failed, ExitCodeError, true, exception.ToString());
			}
		}
	}
}
