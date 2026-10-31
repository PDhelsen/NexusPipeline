using SharpYaml.Serialization;

namespace NexusPipeline.Configuration
{
	public class ConfigurationPipeline : Configuration
	{
		public string Dll { get; }

		public ConfigurationPipeline() : this(
			dll: ""
		)
		{
		}

		[YamlConstructor]
		public ConfigurationPipeline(
			string dll
		) : base()
		{
			Dll = dll;
		}
	}
}
