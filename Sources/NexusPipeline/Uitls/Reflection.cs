using System.Reflection;

namespace NexusPipeline.Uitls
{
	public static class Reflection
	{
		public static IEnumerable<KeyValuePair<T, Type>> GetNexusAttribute<T>(this Assembly assembly) where T : Attribute
		{
			var types = assembly
				.GetTypes()
				.Where(t => t.IsClass && !t.IsAbstract && !t.ContainsGenericParameters);

			List<KeyValuePair<T, Type>> result = new ();
			foreach (var type in types)
			{
				var attribute = type.GetCustomAttribute<T>();
				if (attribute == null)
				{
					continue;
				}

				result.Add(new KeyValuePair<T, Type>(attribute, type));
			}

			return result;
		}
	}
}
