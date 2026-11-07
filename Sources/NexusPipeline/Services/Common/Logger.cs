namespace NexusPipeline.Services.Common
{
	public interface ILogger
	{
		public void Info(string? message);
		public void Warn(string? message);
		public void Error(string? message);
		public void Exception(Exception? message);
	}
}
