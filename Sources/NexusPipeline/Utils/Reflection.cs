using NexusPipeline.Commands;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;

namespace NexusPipeline.Utils
{
	public static class Reflection
	{
		public static string Format(object? value)
		{
			if (value == null)
			{
				return string.Empty;
			}

			if (value.GetType().IsEnum)
			{
				return value.ToString() ?? string.Empty;
			}

			return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
		}

		public static object? Parse(string value, Type type)
		{
			var nullableType = Nullable.GetUnderlyingType(type);
			type = nullableType ?? type;

			if (type == typeof(string))
			{
				return value;
			}

			if (string.IsNullOrEmpty(value))
			{
				if (nullableType != null) return null;
				return Activator.CreateInstance(type);
			}

			if (type.IsEnum)
				return Enum.Parse(type, value, ignoreCase: true);

			return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
		}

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

		public static bool IsGeneric(this Type type, Type definition, out Type generic)
		{
			static bool GenericCheck(Type type, Type definition)
			{
				return type.IsGenericType && type.GetGenericTypeDefinition() == definition;
			}

			if (GenericCheck(type, definition))
			{
				generic = type;
				return true;
			}

			generic = type.GetInterfaces().FirstOrDefault(i => GenericCheck(i, definition))!;
			return generic != null;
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
