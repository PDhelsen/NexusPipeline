using NexusPipeline.Utils;

namespace NexusPipeline.Configuration
{
	public class ConfigurationRegistry
	{
		internal event Action<ConfigurationProject?>? OnProjectChanged;

		private ConfigurationPipeline _pipeline;
		private Dictionary<string, ConfigurationProject> _projects;

		public ConfigurationPipeline Pipeline => _pipeline;
		public ConfigurationProject? Project => GetProject(Pipeline.Active);
		public IReadOnlyCollection<ConfigurationProject> Projects => _projects.Values;

		internal ConfigurationRegistry()
		{
			var pipeline = LoadConfigurationPipeline(Constants.WorkingDirectory);
			if (pipeline == null)
			{
				throw new Exception($"Failed to load pipeline configuration at {Constants.WorkingDirectory}");
			}
			_pipeline = pipeline;

			_projects = new Dictionary<string, ConfigurationProject>();
			foreach (string path in Pipeline.Projects)
			{
				var project = LoadConfigurationProject(path);
				if (project == null)
				{
					throw new Exception($"Failed to load project configuration at {path}");
				}
				_projects.Add(path, project);
			}
		}

		internal void Dispose()
		{
			SaveConfigurationPipeline(_pipeline);

			foreach (var path in Pipeline.Projects)
			{
				SaveConfigurationProject(GetProject(path));
			}
		}

		public void AddProject(string path)
		{
			if (_projects.ContainsKey(path))
			{
				return;
			}

			_pipeline._projects.Add(path);
			_projects.Add(path, LoadConfigurationProject(path) ?? CreateConfigurationProject(path));
		}

		public void RemoveProject(string path)
		{
			if (!_projects.ContainsKey(path))
			{
				return;
			}

			_pipeline._projects.Remove(path);
			_projects.Remove(path);
		}

		public ConfigurationProject? GetProject(string path)
		{
			return _projects.TryGetValue(path, out var project) ? project : null;
		}

		public void SetProjectActive(string path, bool force = false)
		{
			if (path == Pipeline.Active && !force)
			{
				return;
			}

			_pipeline.Active = path;
			OnProjectChanged?.Invoke(Project);
		}

		private static ConfigurationPipeline CreateConfigurationPipeline(string root)
		{
			ConfigurationPipeline config = new  ConfigurationPipeline();
			config.Root = root;
			return config;
		}

		private static ConfigurationProject CreateConfigurationProject(string root)
		{
			ConfigurationProject config = new ConfigurationProject();
			config.Root = root;
			return config;
		}

		private static ConfigurationPipeline? LoadConfigurationPipeline(string root)
		{
			string? path = Path.Combine(root, Constants.ConfigurationPipeline);
			ConfigurationPipeline? config = Yaml.Deserialize<ConfigurationPipeline>(path);

			if (config != null)
			{
				config.Root = root;
			}

			return config;
		}

		private static ConfigurationProject? LoadConfigurationProject(string root)
		{
			string? path = Path.Combine(root, Constants.ConfigurationProject);
			ConfigurationProject? config = Yaml.Deserialize<ConfigurationProject>(path);

			if (config != null)
			{
				config.Root = root;
			}

			return config;
		}

		private static void SaveConfigurationPipeline(ConfigurationPipeline? pipeline)
		{
			if (pipeline == null)
			{
				return;
			}

			string? path = Path.Combine(pipeline.Root, Constants.ConfigurationPipeline);
			Yaml.Serialize<ConfigurationPipeline>(path, pipeline);
		}

		private static void SaveConfigurationProject(ConfigurationProject? project)
		{
			if (project == null)
			{
				return;
			}

			string? path = Path.Combine(project.Root, Constants.ConfigurationProject);
			Yaml.Serialize<ConfigurationProject>(path, project);
		}
	}
}
