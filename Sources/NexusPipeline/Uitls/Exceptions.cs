namespace NexusPipeline.Uitls
{
	public sealed class QuitException : Exception
	{
		public int ExitCode { get; }

		public QuitException(int exitCode = Constants.ExitCodeSuccess, string? message = "Pipeline has been requested to quit.")
			: base(message)
		{
			ExitCode = exitCode;
		}
	}

	public sealed class FlowException : Exception
	{
		public FlowException(string? message)
			: base(message)
		{
		}
	}
}
