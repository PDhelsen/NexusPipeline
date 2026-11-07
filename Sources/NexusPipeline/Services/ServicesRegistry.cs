using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Services
{
	public interface IServices
	{
		public T GetService<T>();
		public object GetService(Type type);
		public T Create<T>(params object[] args);
		public object Create(Type type, params object[] args);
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

		public T GetService<T>() => (T)GetService(typeof(T));
		public object GetService(Type type)
		{
			if (_provider == null)
			{
				throw new FlowException("Services Registry is not initialized yet");
			}

			var service = _provider.GetService(type);

			if (service == null)
			{
				throw new FlowException($"Services {type.Name} is not registered");
			}

			return service;
		}

		public T Create<T>(params object[] args) => (T)Create(typeof(T), args);
		public object Create(Type type, params object[] args)
		{
			if (_provider == null)
			{
				throw new FlowException("Services Registry is not initialized yet");
			}

			return ActivatorUtilities.CreateInstance(_provider, type, args);
		}
	}
}
