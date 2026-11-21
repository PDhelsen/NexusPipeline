using NexusPipeline.Commands;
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

		public static string GetCommandlet<TCommand>() where TCommand : Command
			=> GetCommandlet(typeof(TCommand));
		public static string GetCommandlet(Type type)
			=> GetCommandlet(type, type.GetCustomAttribute<CommandAttribute>());
		public static string GetCommandlet(Type type, CommandAttribute? attribute)
		{
			if (!type.IsAssignableTo(typeof(Command)))
			{
				return string.Empty;
			}

			return attribute?.Commandlet ?? type.Name;
		}

		public static bool IsValidCommandOverride(CommandDescriptor? common, CommandDescriptor? extension)
		{
			return common != null && extension != null && common.Command != extension.Command
				&& common.Command.IsAssignableFrom(extension.Command);
		}
	}
}
