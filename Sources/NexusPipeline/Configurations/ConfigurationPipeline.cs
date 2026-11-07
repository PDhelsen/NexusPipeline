using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfigurationPipeline : IConfiguration
	{
		public string Dll { get; }
	}

	public class ConfigurationPipeline : Configuration, IConfigurationPipeline
	{
		[YamlInclude] public string dll = string.Empty;

		[YamlIgnore] public string Dll => GetPath(dll);
	}
}
