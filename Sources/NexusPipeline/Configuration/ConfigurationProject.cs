namespace NexusPipeline.Configuration
{
	public class ConfigurationProject
	{
		public string Root { get; }
		public string Name { get; }
		public string Dll { get; }

		public ConfigurationProject(
			string root,
			string name = "",
			string dll = ""
		)
		{
			Root = root;
			Name = !string.IsNullOrEmpty(name) ? name : Path.GetFileNameWithoutExtension(root);
			Dll = dll;
		}

		public string GetPath(string path)
		{
			return Path.Combine(Root, path);
		}
	}
}
