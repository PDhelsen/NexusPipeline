namespace NexusPipeline.Services.Common
{
	public enum LoggerStyle
	{
		Info, Important, Warning, Error, Exception
	}

	public interface ILogger
	{
		public void Info(string? message);
		public void Important(string? message);
		public void Warn(string? message);
		public void Error(string? message);
		public void Exception(Exception? message);

		public void Print(string? message, LoggerStyle style = LoggerStyle.Info, bool trim = true);
	}
}
