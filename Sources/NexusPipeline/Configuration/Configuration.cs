using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfig
	{
		public string Root { get; }
	} 

	public abstract class Configuration : IConfig
	{
		[YamlIgnore] public string root = string.Empty;

		[YamlIgnore] public string Root => root;

		protected string GetPath(string path) => Path.Combine(Root, path);
	}
}
