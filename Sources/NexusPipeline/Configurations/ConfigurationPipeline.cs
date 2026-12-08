using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfigurationPipeline : IConfiguration
	{
		public string Dll { get; }
		public string Installs { get; }
	}

	public class ConfigurationPipeline : Configuration, IConfigurationPipeline
	{
		[YamlInclude] public string dll = string.Empty;

		[YamlIgnore] public string Dll => GetPath(dll);
		[YamlIgnore] public string Installs => GetPath("Resources/Installs");
	}
}
