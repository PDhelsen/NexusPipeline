namespace NexusPipeline.Configuration
{
	public class ConfigurationPipeline
	{
		public string Root { get; }
		internal List<string> _projects { get; set; }
		public IReadOnlyCollection<string> Projects => _projects;
		public string Active { get; internal set; }
		public string Dll { get; }

		public ConfigurationPipeline(
			string root,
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
