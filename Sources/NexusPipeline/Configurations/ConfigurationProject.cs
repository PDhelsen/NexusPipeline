using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfigurationProject : IConfiguration
	{
		public string Name { get; }
		public string Dll { get; }
		public Dictionary<string, string> Shortcuts { get; }
	}

	public class ConfigurationProject : Configuration, IConfigurationProject
	{
		[YamlInclude] public string dll = string.Empty;
		[YamlInclude] public Dictionary<string, string> shortcuts = new Dictionary<string, string>();

		[YamlIgnore] public string Name => Path.GetFileNameWithoutExtension(Root);
		[YamlIgnore] public string Dll => GetPath(dll);
		[YamlIgnore] public Dictionary<string, string> Shortcuts => shortcuts;

	}
}
