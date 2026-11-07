using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using System;
using System.Reflection;
using System.Runtime.Loader;

namespace NexusPipeline.Utils
{
	public static class Reflection
	{
		public static Assembly? LoadAssembly(string? path)
		{
			if (!File.Exists(path) || Path.GetExtension(path) != ".dll")
			{
				return null;
			}

			return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
		}

		public static KeyValuePair<Type, T>[] GetMarkedType<T>(this Assembly assembly) where T : Attribute
		{
			return assembly.GetTypes()
				.Where(t => t.IsClass && !t.IsAbstract && !t.ContainsGenericParameters)
				.Select(t => new
				{
					Type = t,
					Attribute = t.GetCustomAttribute<T>()
				})
				.Where(t => t.Attribute != null)
				.Select(t => new KeyValuePair<Type, T>(t.Type, t.Attribute!))
				.ToArray();
		}

		public static KeyValuePair<PropertyInfo, T>[] GetMarkedProperties<T>(this Type type) where T : Attribute
		{
			return type.GetProperties()
				.Select(p => new
				{
					Property = p,
					Attribute = p.GetCustomAttribute<T>()
				})
				.Where(p => p.Attribute != null)
				.Select(p => new KeyValuePair<PropertyInfo, T>(p.Property, p.Attribute!))
				.ToArray();
		}

		public static Type? FindParent(this Type? type, Predicate<Type> match)
		{
			Type? parent = null;
			for (var current = type; current != null; current = current.BaseType)
			{
				if (match.Invoke(current))
				{
					parent = current;
					break;
				}
			}

			return parent;
		}

		public static Type[] FindGenerics(this Type? type, Type[] baseType)
		{
			if (type == null || !type.IsGenericType)
			{
				throw new InvalidDataException($"Invalid type");
			}

			var generics = type.GetGenericArguments();
			if (generics.Length == 0 || generics.Length != baseType.Length)
			{
				throw new InvalidDataException($"{type.Name} doesn't match the expect generic declaration");
			}

			for (var index = 0; index < baseType.Length; ++index)
			{
				if (!baseType[index].IsAssignableFrom(generics[index]))
				{
					throw new InvalidDataException($"{generics[index].Name} must inherit from {baseType[index].Name}.");
				}
			}

			return generics;
		}

		public static (ConstructorInfo, KeyValuePair<ParameterInfo, int>[]) FindConstructor(
			this Type type, IEnumerable<PropertyInfo> properties)
		{
			var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
			var match = constructors.Where(constructor =>
			{
				var parameters = constructor.GetParameters();
				return parameters.Length == properties.Count() &&
					properties.All(property => parameters.Any(parameter => Match(parameter, property)));
			}).ToArray();

			if (match.Length != 1)
			{
				throw new InvalidDataException($"{type.Name} doesn't have exactly constructor match all the marked properties");
			}

			var constructor = match.First();
			var parameters = constructor.GetParameters()
				.Select(parameter =>
				{
					var index = properties
						.Select((property, index) => new { property, index })
						.Where(x => Match(parameter, x.property))
						.Select(x => x.index)
						.Single();

					return new KeyValuePair<ParameterInfo, int>(parameter, index);

				})
				.ToArray();

			return (constructor, parameters);

			static bool Match(ParameterInfo parameter, PropertyInfo property)
			{
				return string.Equals(parameter.Name, property.Name, StringComparison.OrdinalIgnoreCase)
					&& property.PropertyType == parameter.ParameterType;
			}
		}

		public static T CreateWithDefaultParameters<T>() => (T)CreateWithDefaultParameters(typeof(T));
		public static object CreateWithDefaultParameters(this Type type)
		{
			var constructor = type.GetConstructors().First();
			var parameters = constructor.GetParameters();
			var arguments = parameters
				.Select(p => p.HasDefaultValue ? p.DefaultValue : null)
				.ToArray();

			return constructor.Invoke(arguments);
		}
	}
}
