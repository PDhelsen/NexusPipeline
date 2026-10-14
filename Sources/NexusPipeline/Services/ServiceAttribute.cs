using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace NexusPipeline.Services
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public sealed class ServiceAttribute : Attribute
	{
		public ServiceLifetime Lifetime { get; }
		public Type? Target { get; }

		public ServiceAttribute(ServiceLifetime lifetime, Type? target = null)
		{
			Lifetime = lifetime;
			Target = target;
		}
	}
}
