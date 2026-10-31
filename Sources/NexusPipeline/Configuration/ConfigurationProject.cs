using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public class ConfigurationProject : Configuration
	{
		[YamlIgnore] public string Name { get; private set; }
		public string Dll { get; }

		public ConfigurationProject() : this(
			dll: ""
		)
		{
		}

		[YamlConstructor]
		public ConfigurationProject(
			string dll
		) : base()
		{
			Name = string.Empty;
			Dll = dll;
		}

		internal override void SetRoot(string root)
		{
			base.SetRoot(root);
			Name = Path.GetFileNameWithoutExtension(Root);
		}
	}
}
