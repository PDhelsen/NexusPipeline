using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(ILogger))]
	internal class Logger : ILogger
	{
		public void Info(string? message)
		{
			if (message == null)
			{
				return;
			}

			Console.ForegroundColor = ConsoleColor.White;
			Print(message, false);
		}

		public void Warn(string? message)
		{
			if (message == null)
			{
				return;
			}

			Console.ForegroundColor = ConsoleColor.Yellow;
			Print(message, false);
		}

		public void Error(string? message)
		{
			if (message == null)
			{
				return;
			}

			Console.ForegroundColor = ConsoleColor.Red;
			Print(message, true);
		}

		public void Exception(Exception? message)
		{
			if (message == null)
			{
				return;
			}

			Console.ForegroundColor = ConsoleColor.Magenta;
			Print(message.ToMessage(), true);
		}

		private void Print(string? message, bool error)
		{
			if (message == null)
			{
				return;
			}

			if (error)
			{

			}

			var stream = error ? Console.Error : Console.Out;
			stream.WriteLine(message);
		}
	}
}
