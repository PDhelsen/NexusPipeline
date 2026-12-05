using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;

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
