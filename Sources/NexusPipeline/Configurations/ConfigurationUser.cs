using SharpYaml.Serialization;
using System;

namespace NexusPipeline.Configuration
{
	public interface IConfigurationUser : IConfiguration
	{
		public IReadOnlyList<string> Projects { get; }
		public string Active { get; }
		public IReadOnlyDictionary<string, string> Programs { get; }
	}

	public class ConfigurationUser : Configuration, IConfigurationUser
	{
		[YamlInclude] public List<string> projects = new List<string>();
		[YamlInclude] public string active = string.Empty;
		[YamlInclude] public Dictionary<string, string> programs = new Dictionary<string, string>();

		[YamlIgnore] public IReadOnlyList<string> Projects => projects;
		[YamlIgnore] public string Active => active;
		[YamlIgnore] public IReadOnlyDictionary<string, string> Programs => programs;
	}
}
