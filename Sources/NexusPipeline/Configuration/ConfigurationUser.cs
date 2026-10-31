using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public class ConfigurationUser : Configuration
	{
		internal List<string> _projects;
		internal string _active;

		public IReadOnlyList<string> Projects => _projects;
		public string Active => _active;

		public ConfigurationUser() : this(
			projects: null,
			active: ""
		)
		{
		}

		[YamlConstructor]
		public ConfigurationUser(
			List<string>? projects,
			string active
		) : base()
		{
			_projects = projects ?? new List<string>();
			_active = active;
		}
	}
}
