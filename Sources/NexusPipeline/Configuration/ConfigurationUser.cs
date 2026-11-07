using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfigUser : IConfig
	{
		public IReadOnlyList<string> Projects { get; }
		public string Active { get; }
	}

	public class ConfigurationUser : Configuration, IConfigUser
	{
		[YamlInclude] public List<string> projects = new List<string>();
		[YamlInclude] public string active = string.Empty;

		[YamlIgnore] public IReadOnlyList<string> Projects => projects;
		[YamlIgnore] public string Active => active;
	}
}
