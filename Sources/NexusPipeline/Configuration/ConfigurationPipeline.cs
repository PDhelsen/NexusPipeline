using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfigPipeline : IConfig
	{
		public string Dll { get; }
	}

	public class ConfigurationPipeline : Configuration, IConfigPipeline
	{
		[YamlInclude] public string dll = string.Empty;

		[YamlIgnore] public string Dll => GetPath(dll);
	}
}
