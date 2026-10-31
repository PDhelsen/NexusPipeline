namespace NexusPipeline.Configuration
{
	public class ConfigurationRegistry
	{
		internal event Action<ConfigurationProject?>? OnProjectChanged;

		private ConfigurationPipeline _pipeline;
		private ConfigurationUser _user;
		private Dictionary<string, ConfigurationProject> _projects;

		public ConfigurationPipeline Pipeline => _pipeline;
		public ConfigurationUser User => _user;
		public ConfigurationProject? Project => GetProject(_user.Active);

		internal ConfigurationRegistry()
		{
			_pipeline = new ConfigurationPipeline();
			_user = new ConfigurationUser();
			_projects = new Dictionary<string, ConfigurationProject>();
		}

		internal void Dispose()
		{
			Configuration.Save<ConfigurationPipeline>(_pipeline);
			Configuration.Save<ConfigurationUser>(_user);

			foreach (var path in _user.Projects)
			{
				Configuration.Save<ConfigurationProject>(GetProject(path));
			}
		}

		internal void Load(string root)
		{
			_pipeline = Configuration.Load<ConfigurationPipeline>(root);
			_user = Configuration.LoadOrCreate<ConfigurationUser>(root);

			foreach (string path in _user.Projects)
			{
				_projects.Add(path, Configuration.Load<ConfigurationProject>(path));
			}

			SetProjectActive(_user.Active, true);
		}

		public void AddProject(string path)
		{
			if (_projects.ContainsKey(path))
			{
				return;
			}

			_user._projects.Add(path);
			_projects.Add(path, Configuration.LoadOrCreate<ConfigurationProject>(path));
		}

		public void RemoveProject(string path)
		{
			if (!_projects.ContainsKey(path))
			{
				return;
			}

			_user._projects.Remove(path);
			_projects.Remove(path);
		}

		public ConfigurationProject? GetProject(string path)
		{
			return _projects.TryGetValue(path, out var project) ? project : null;
		}

		public void SetProjectActive(string path, bool force = false)
		{
			if (path == _user.Active && !force)
			{
				return;
			}

			_user._active = path;
			OnProjectChanged?.Invoke(Project);
		}
	}
}
