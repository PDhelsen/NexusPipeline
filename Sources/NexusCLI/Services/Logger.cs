using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(ILogger))]
	internal class Logger : ILogger
	{
		public void Info(string? message) => Print(message, LoggerStyle.Info);
		public void Important(string? message) => Print(message, LoggerStyle.Important);
		public void Warn(string? message) => Print(message, LoggerStyle.Warning);
		public void Error(string? message) => Print(message, LoggerStyle.Error);
		public void Exception(Exception? message) => Print(message?.ToMessage(), LoggerStyle.Exception);

		public void Print(string? message, LoggerStyle style = LoggerStyle.Info, bool trim = true)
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

			bool error = style == LoggerStyle.Error || style == LoggerStyle.Exception;
			Console.ForegroundColor = style switch
			{
				LoggerStyle.Info => ConsoleColor.White,
				LoggerStyle.Important => ConsoleColor.Green,
				LoggerStyle.Warning => ConsoleColor.Yellow,
				LoggerStyle.Error => ConsoleColor.Red,
				LoggerStyle.Exception => ConsoleColor.Magenta,
				_ => ConsoleColor.White
			};

			var stream = error ? Console.Error : Console.Out;
			stream.WriteLine(message);
		}
	}
}
