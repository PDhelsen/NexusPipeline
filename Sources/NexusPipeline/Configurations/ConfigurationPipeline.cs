using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfigurationPipeline : IConfiguration
	{
		public string Dll { get; }
		public string Installs { get; }
		public string Framework { get; }
		public string Engine { get; }
	}

	public class ConfigurationPipeline : Configuration, IConfigurationPipeline
	{
		[YamlInclude] public string dll = string.Empty;

		[YamlIgnore] public string Dll => GetPath(dll);
		[YamlIgnore] public string Installs => GetPath("Resources/Installs");
		[YamlIgnore] public string Framework
		{
			get
			{
				var path = Path.Combine(Installs, nameof(Framework));
				return Directory.Exists(path) ? path : string.Empty;
			}
		}
		[YamlIgnore] public string Engine
		{
			get
			{
				var path = Path.Combine(Installs, nameof(Engine));
				return Directory.Exists(path) ? path : string.Empty;
			}
		}
	}
}
