using Microsoft.Extensions.DependencyInjection;

namespace NexusPipeline.Services
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public sealed class ServiceAttribute : Attribute
	{
		public ServiceLifetime Lifetime { get; }
		public Type? Service { get; }

		public ServiceAttribute(ServiceLifetime lifetime, Type? service = null)
		{
			Lifetime = lifetime;
			Service = service;
		}
	}
}
