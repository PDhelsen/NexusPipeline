using System.Reflection;
using System.Runtime.Loader;

namespace NexusPipeline.Utils
{
	public static class Reflection
	{
		public static Assembly? LoadAssembly(string path)
		{
			if (!File.Exists(path) || Path.GetExtension(path) != ".dll")
			{
				return null;
			}

			return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
		}

		public static IReadOnlyList<KeyValuePair<Type, T>> GetMarkedType<T>(this Assembly assembly) where T : Attribute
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

		public static IReadOnlyList<KeyValuePair<PropertyInfo, T>> GetMarkedProperties<T>(this Type type) where T : Attribute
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
	}
}
