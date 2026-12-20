using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using System.Diagnostics;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IProcess))]
	internal class ProcessCLI : NexusPipeline.Services.Process
	{
		public ProcessCLI(ILogger logger, IConfigurations configurations) : base(logger, configurations)
		{
		}

		protected override ProcessStartInfo CreateStartInfo(ProcessInfo info, IConfigurationProject? project)
		{
			var start = base.CreateStartInfo(info, project);
			start.CreateNoWindow = true;
			return start;
		}
	}
}
