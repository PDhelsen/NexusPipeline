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
			string root = Directory.GetCurrentDirectory();

			string config = Path.Combine(root, Constants.ConfigurationPipeline);
			_pipeline =  Yaml.Deserialize<ConfigurationPipeline>(config) ?? new ConfigurationPipeline(root);

			_projects = new Dictionary<string, ConfigurationProject>();
			foreach (var path in Pipeline.Projects)
			{
				config = Path.Combine(path, Constants.ConfigurationProject);
				_projects.Add(path, Yaml.Deserialize<ConfigurationProject>(config) ?? new ConfigurationProject(root));
			}
		}

		internal void Dispose()
		{
			string root = Directory.GetCurrentDirectory();

			string config = Path.Combine(root, Constants.ConfigurationPipeline);
			Yaml.Serialize(config, _pipeline);

			foreach (var path in Pipeline.Projects)
			{
				config = Path.Combine(path, Constants.ConfigurationProject);
				Yaml.Serialize(config, GetProject(path));
			}
		}

		public void AddProject(string path)
		{
			if (_projects.ContainsKey(path))
			{
				return;
			}

			string config = Path.Combine(path, Constants.ConfigurationProject);

			_pipeline._projects.Add(path);
			_projects.Add(path, File.Exists(config) ? new ConfigurationProject(path) : new ConfigurationProject(path));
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
	}
}
