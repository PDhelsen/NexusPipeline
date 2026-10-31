using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public class ConfigurationPipeline
	{
		[YamlIgnore] public string Root { get; internal set; }
		internal List<string> _projects { get; set; }
		public IReadOnlyList<string> Projects => _projects;
		public string Active { get; internal set; }
		public string Dll { get; }

		[YamlConstructor]
		internal ConfigurationPipeline(
			string root = "",
			List<string>? projects = null,
			string active = "",
			string dll = ""
		)
		{
			Root = root;
			_projects = projects ?? new List<string>();
			Active = active;
			Dll = dll;
		}

		public string GetPath(string path)
		{
			return Path.Combine(Root, path);
		}
	}
}
