namespace NexusPipeline.Utils
{
	public class QuitException : Exception
	{
		public const string DefaultMessage = "Pipeline has been requested to quit.";

		public int ExitCode { get; }

		public QuitException(int exitCode, string? message = null)
			: base(message)
		{
			ExitCode = exitCode;
		}
	}

	public class FlowException : Exception
	{
		public FlowException(string? message = null)
			: base(message)
		{
		}
	}

	public class CommandException : Exception
	{
		public CommandException(string? message = null)
			: base(message)
		{
		}
	}

	public static class ExceptionExtension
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
