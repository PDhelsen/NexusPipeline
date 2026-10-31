using NexusPipeline.Utils;
using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public abstract class Configuration
	{
		[YamlIgnore] public string Root { get; private set; }

		protected Configuration()
		{
			Root = string.Empty;
		}

		internal virtual void SetRoot(string root)
		{
			Root = root;
		}

		public string GetPath(string path)
		{
			return Path.Combine(Root, path);
		}

		internal static string GetFilePath<T>() where T : Configuration
		{
			string name = typeof(T).Name.Substring(typeof(Configuration).Name.Length);
			return Path.Combine(nameof(Paths.Configs), $"{name}.pipeline");
		}

		internal static T Create<T>(string root) where T : Configuration, new()
		{
			T config = new T();
			config.SetRoot(root);
			return config;
		}

		internal static T Load<T>(string root) where T : Configuration
		{
			T? config = TryLoad<T>(root);
			if (config == null)
			{
				throw new Exception($"Failed to load {GetFilePath<T>()} file at {root}");
			}

			return config;
		}

		internal static T? TryLoad<T>(string root) where T : Configuration
		{
			string path = Path.Combine(root, GetFilePath<T>());

			T? config = Yaml.Deserialize<T>(path);
			if (config != null)
			{
				config.SetRoot(root);
			}

			return config;
		}

		internal static T LoadOrCreate<T>(string root) where T : Configuration, new()
		{
			return TryLoad<T>(root) ?? Create<T>(root);
		}

		internal static void Save<T>(T? config) where T : Configuration
		{
			if (config == null)
			{
				return;
			}

			string path = Path.Combine(config.Root, GetFilePath<T>());
			Yaml.Serialize<T>(path, config);
		}
	}
}
