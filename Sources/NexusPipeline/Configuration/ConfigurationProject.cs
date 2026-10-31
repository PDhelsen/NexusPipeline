using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public class ConfigurationProject
	{
		[YamlIgnore] public string Root { get; internal set; }
		public string Name { get; }
		public string Dll { get; }

		[YamlConstructor]
		internal ConfigurationProject(
			string root = "",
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
