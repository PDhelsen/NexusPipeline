using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Execution;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;

namespace NexusCLI.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IProcess))]
	internal class ProcessCLI : Process
	{
		public ProcessCLI(ILogger logger) : base(logger)
		{
		}

		protected override System.Diagnostics.ProcessStartInfo CreateStartInfo(ProcessInfo info, ExecutorContext context)
		{
			var start = base.CreateStartInfo(info, context);
			start.CreateNoWindow = true;
			return start;
		}
	}
}
