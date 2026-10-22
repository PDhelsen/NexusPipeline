namespace NexusPipeline.Utils
{
	public sealed class QuitException : Exception
	{
		public int ExitCode { get; }

		public QuitException(int exitCode = Constants.ExitCodeSuccess, string? message = null)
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

	public sealed class CommandException : Exception
	{
		public CommandException(string? message)
			: base(message)
		{
		}
	}

	public static class ExceptionExtention
	{
		public static string ToMessage(this Exception exception)
		{
			string result = exception.Message;
			result += Environment.NewLine;
			result += exception.StackTrace;
			return result;
		}
	}
}
