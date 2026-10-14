using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NexusPipeline.Uitls;
using System.Reflection;

namespace NexusPipeline.Services
{
	public sealed class ServicesRegistry
	{
		private ServiceCollection _collection;
		private ServiceProvider? _provider;

		internal IServiceCollection Collection => _collection;
		internal IServiceProvider Provider
		{
			get
			{
				EnsureState(true);
				return _provider!;
			}
		}

		internal ServicesRegistry()
		{
			_collection = new ServiceCollection();
			_provider = null;
		}

		internal void Dispose()
		{
			_provider?.Dispose();
		}

		internal void Build()
		{
			EnsureState(false);
			_provider = _collection.BuildServiceProvider();
		}

		public void AddServices(Assembly assembly)
		{
			EnsureState(false);
			var types = assembly.GetNexusAttribute<ServiceAttribute>();
			foreach (var (attribute, type) in types)
			{
				var targetType = attribute.Target != null ? attribute.Target : type;
				if (!targetType.IsAssignableFrom(type))
				{
					throw new InvalidOperationException($"{type.Name} does not implement or inherit {targetType.Name}.");
				}

				var descriptor = ServiceDescriptor.Describe(targetType, type, attribute.Lifetime);
				_collection.Add(descriptor);
			}
		}

		public void AddSingleton<TImplementation>(TImplementation instance)
			where TImplementation : class
		{
			EnsureState(false);
			_collection.AddSingleton<TImplementation>(instance);
		}

		public void AddSingleton<TImplementation>()
			where TImplementation : class
		{
			EnsureState(false);
			_collection.AddSingleton<TImplementation>();
		}

		public void AddSingleton<TInterface, TImplementation>()
			where TInterface : class
			where TImplementation : class, TInterface
		{
			EnsureState(false);
			_collection.AddSingleton<TInterface, TImplementation>();
		}

		public void AddTransient<TImplementation>()
			where TImplementation : class
		{
			EnsureState(false);
			_collection.AddTransient<TImplementation>();
		}

		public void AddTransient<TInterface, TImplementation>()
			where TInterface : class
			where TImplementation : class, TInterface
		{
			EnsureState(false);
			_collection.AddTransient<TInterface, TImplementation>();
		}

		private void EnsureState(bool created)
		{
			if (!created && _provider != null)
			{
				throw new FlowException("Services Registry was not properly built, provider is already created");
			}

			if (created && _provider == null)
			{
				throw new FlowException("Services Registry was not properly built, provider was not created");
			}
		}
	}
}
