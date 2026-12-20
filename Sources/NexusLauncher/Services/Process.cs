using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Configuration;
using NexusPipeline.Services;

namespace NexusLauncher.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IProcess))]
	internal class ProcessLauncher : Process
	{
		public ProcessLauncher(ILogger logger, IConfigurations configurations) : base(logger, configurations)
		{
		}
	}
}
