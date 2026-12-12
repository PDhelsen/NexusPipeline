using SharpYaml;
using SharpYaml.Serialization;

namespace NexusPipeline.Misc
{
	public static class Yaml
	{
		private sealed class UnixPathConverter : YamlConverter<string>
		{
			public override string? Read(YamlReader reader)
			{
				var value = reader.ScalarValue;
				reader.Read();
				return value?.Replace('\\', '/');
			}

			public override void Write(YamlWriter writer, string? value)
			{
				writer.WriteScalar(value?.Replace('\\', '/'));
			}
		}

		private static YamlSerializerOptions Options = new YamlSerializerOptions
		{
			Converters =
			[
				new UnixPathConverter()
			]
		};

		public static void Serialize<T>(string? path, T data)
		{
			if (string.IsNullOrEmpty(path))
			{
				return;
			}

			string yaml = YamlSerializer.Serialize(data, Options);
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.WriteAllText(path, yaml);
		}

		public static async Task SerializeAsync<T>(string? path, T data)
		{
			if (string.IsNullOrEmpty(path))
			{
				return;
			}

			string yaml = YamlSerializer.Serialize(data, Options);
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			await File.WriteAllTextAsync(path, yaml);
		}

		public static T? Deserialize<T>(string? path)
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return default;
			}

			string yaml = File.ReadAllText(path);
			return YamlSerializer.Deserialize<T>(yaml, Options);
		}

		public static async Task<T?> DeserializeAsync<T>(string? path)
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return default;
			}

			string yaml = await File.ReadAllTextAsync(path);
			return YamlSerializer.Deserialize<T>(yaml, Options);
		}
	}
}
