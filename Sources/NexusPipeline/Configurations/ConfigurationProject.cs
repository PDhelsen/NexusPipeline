using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfigurationProject : IConfiguration
	{
		public string Name { get; }
		public string Dll { get; }
	}

	public class ConfigurationProject : Configuration, IConfigurationProject
	{
		[YamlInclude] public string dll = string.Empty;

		[YamlIgnore] public string Name => Path.GetFileNameWithoutExtension(Root);
		[YamlIgnore] public string Dll => GetPath(dll);
	}
}
