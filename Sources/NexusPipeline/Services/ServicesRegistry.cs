using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Services
{
	public interface IServices
	{
		public T Create<T>(params object[] args);
		public T Create<T>(Type type, params object[] args);
	}

	public sealed class ServicesRegistry : IServices
	{
		private ServiceCollection _collection = new ServiceCollection();
		private ServiceProvider? _provider = null;

		internal void Initialize()
		{
			if (_provider != null)
			{
				throw new FlowException("Services Registry is already initialized");
			}

			_provider = _collection.BuildServiceProvider();
		}

		internal void Shutdown()
		{
			if (_provider == null)
			{
				throw new FlowException("Services Registry is not initialized yet");
			}

			_provider!.Dispose();
		}

		public void AddServices(Assembly assembly)
		{
			if (_provider != null)
			{
				throw new FlowException("Services Registry is already initialized");
			}

			var types = assembly.GetMarkedType<ServiceAttribute>();
			foreach (var (type, attribute) in types)
			{
				AddService(type, attribute.Service, attribute.Lifetime);
			}
		}

		public void AddService(Type type, Type? service = null, ServiceLifetime lifetime = ServiceLifetime.Singleton)
		{
			if (_provider != null)
			{
				throw new FlowException("Services Registry is already initialized");
			}

			service ??= type;
			if (!service.IsAssignableFrom(type))
			{
				throw new InvalidOperationException($"{type.Name} does not implement or inherit {service.Name}.");
			}

			var descriptor = ServiceDescriptor.Describe(service ?? type, type, lifetime);
			_collection.Add(descriptor);
		}

		public void AddService<TService>(object type) => AddService(type, typeof(TService));
		public void AddService(object type, Type? service = null)
		{
			if (_provider != null)
			{
				throw new FlowException("Services Registry is already initialized");
			}

			_collection.AddSingleton(service ?? type.GetType(), type);
		}

		public T Create<T>(params object[] args) => Create<T>(typeof(T), args);
		public T Create<T>(Type type, params object[] args)
		{
			if (_provider == null)
			{
				throw new FlowException("Services Registry is not initialized yet");
			}

			return (T)ActivatorUtilities.CreateInstance(_provider!, type, args);
		}
	}
}
