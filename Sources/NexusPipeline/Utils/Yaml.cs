using SharpYaml;

namespace NexusPipeline.Utils
{
	public static class Yaml
	{
		public static void Serialize<T>(string? path, T data)
		{
			if (string.IsNullOrEmpty(path))
			{
				return;
			}

			string yaml = YamlSerializer.Serialize(data);
			File.WriteAllText(path, yaml);
		}

		public static async Task SerializeAsync<T>(string? path, T data)
		{
			if (string.IsNullOrEmpty(path))
			{
				return;
			}

			string yaml = YamlSerializer.Serialize(data);
			await File.WriteAllTextAsync(path, yaml);
		}

		public static T? Deserialize<T>(string? path)
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return default;
			}

			string yaml = File.ReadAllText(path);
			return YamlSerializer.Deserialize<T>(yaml);
		}

		public static async Task<T?> DeserializeAsync<T>(string? path)
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return default;
			}

			string yaml = await File.ReadAllTextAsync(path);
			return YamlSerializer.Deserialize<T>(yaml);
		}
	}
}
