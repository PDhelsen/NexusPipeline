using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;

namespace NexusLauncher.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IInput))]
	internal class ProxyInput : Input
	{
		public override Task<string> GetInput()
		{
			throw new NotImplementedException();
		}
	}
}
