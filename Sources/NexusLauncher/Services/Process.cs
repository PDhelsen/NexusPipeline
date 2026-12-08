using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;

namespace NexusLauncher.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IProcess))]
	internal class ProcessLauncher : Process
	{
		public ProcessLauncher(ILogger logger) : base(logger)
		{
		}
	}
}
