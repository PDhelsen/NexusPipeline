using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public interface IConfiguration
	{
		public string Root { get; }
	} 

	public abstract class Configuration : IConfiguration
	{
		[YamlIgnore] public string root = string.Empty;

		[YamlIgnore] public string Root => root;

		protected string GetPath(string path) => Path.Combine(Root, path);
	}
}
