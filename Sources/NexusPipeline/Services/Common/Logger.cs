using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Utils;

namespace NexusPipeline.Services.Common
{
	public enum LogLevel
	{
		Info, Important, Warning, Error, Exception
	}

	public interface ILogger
	{
		public event Action<string, LogLevel> OnLog;

		public void Info(string? message);
		public void Important(string? message);
		public void Warn(string? message);
		public void Error(string? message);
		public void Exception(Exception? message);

		public void Log(string? message, LogLevel style = LogLevel.Info, bool trim = true);
	}

	[Service(ServiceLifetime.Singleton, typeof(ILogger))]
	public class Logger : ILogger
	{
		public event Action<string, LogLevel>? OnLog;

		public void Info(string? message) => Log(message, LogLevel.Info);
		public void Important(string? message) => Log(message, LogLevel.Important);
		public void Warn(string? message) => Log(message, LogLevel.Warning);
		public void Error(string? message) => Log(message, LogLevel.Error);
		public void Exception(Exception? message) => Log(message?.ToMessage(), LogLevel.Exception);

		public void Log(string? message, LogLevel style = LogLevel.Info, bool trim = true)
		{
			if (message == null)
			{
				return;
			}

			if (trim)
			{
				message = message.TrimEnd();
				if (string.IsNullOrEmpty(message))
				{
					return;
				}
			}

			OnLog?.Invoke(message, style);
		}
	}
}
