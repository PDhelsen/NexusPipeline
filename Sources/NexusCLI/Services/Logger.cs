using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(ILogger))]
	internal class Logger : ILogger
	{
		public event Action<string, LoggerStyle>? OnLog;

		public void Log(string? message, LoggerStyle style = LoggerStyle.Info, bool trim = true)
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
