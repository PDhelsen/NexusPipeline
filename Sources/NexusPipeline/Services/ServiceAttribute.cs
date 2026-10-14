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

	public static class ServiceAttributeExtension
	{
		public static void AddServices(this IServiceCollection services, Assembly assembly)
		{
			var types = assembly
				.GetTypes()
				.Where(t => t.IsClass && !t.IsAbstract && !t.ContainsGenericParameters);

			foreach (var implementationType in types)
			{
				var attribute = implementationType.GetCustomAttribute<ServiceAttribute>();
				if (attribute == null)
				{
					continue;
				}

				var targetType = attribute.Target != null ? attribute.Target : implementationType;
				if (!targetType.IsAssignableFrom(implementationType))
				{
					throw new InvalidOperationException($"{implementationType.Name} does not implement or inherit {targetType.Name}.");
				}

				var descriptor = ServiceDescriptor.Describe(targetType, implementationType, attribute.Lifetime);
				services.Add(descriptor);
			}
		}
	}
}
