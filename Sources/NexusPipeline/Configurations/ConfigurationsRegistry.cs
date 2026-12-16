using NexusPipeline.Misc;

namespace NexusPipeline.Configuration
{
	public interface IConfigurations
	{
		public event Action<IConfigurationProject?> OnProjectChanged;
		public event Action<IConfigurationProject?, bool> OnProjectsChanged;

		public IConfigurationPipeline Pipeline { get; }
		public IConfigurationUser User { get; }
		public IReadOnlyCollection<IConfigurationProject> Projects { get; }
		public IConfigurationProject? Project { get; }
		public Paths Paths { get; }

		public void AddProject(string path);
		public void RemoveProject(string path);
		public IConfigurationProject? GetProject(string path);
		public void SetActiveProject(string path, bool force = false);
		public bool IsTrackedProject(string path);

		public void Save();
	}

	public sealed class ConfigurationsRegistry : IConfigurations
	{
		public event Action<IConfigurationProject?>? OnProjectChanged;
		public event Action<IConfigurationProject?, bool>? OnProjectsChanged;

		private ConfigurationPipeline? _pipeline = null;
		private ConfigurationUser? _user = null;
		private Dictionary<string, ConfigurationProject>? _projects = null;
		private Paths? _paths = null;

		public IConfigurationPipeline Pipeline => _pipeline ?? throw new FlowException("Configuration Registry is not initialized yet");
		public IConfigurationUser User => _user ?? throw new FlowException("Configuration Registry is not initialized yet");
		public IReadOnlyCollection<IConfigurationProject> Projects => (_projects ?? throw new FlowException("Configuration Registry is not initialized yet")).Values;
		public IConfigurationProject? Project => GetProject(User.Active);
		public Paths Paths => _paths ?? throw new FlowException("Configuration Registry is not initialized yet");

		internal void Initialize()
		{
			_paths = new Paths(Paths.InstallDirectory, true);
		}

		internal void Shutdown()
		{
			_paths?.Dispose();
		}

		public void Load(string root)
		{
			if (_pipeline != null || _user != null || _projects != null)
			{
				throw new FlowException("Configuration Registry is already initialized");
			}

			_pipeline = Load<ConfigurationPipeline>(root);
			_user = LoadOrCreate<ConfigurationUser>(root);

			_projects = new Dictionary<string, ConfigurationProject>();
			foreach (string path in _user.projects)
			{
				_projects.Add(path, Load<ConfigurationProject>(path));
			}
		}

		public void Save()
		{
			if (_pipeline == null || _user == null || _projects == null)
			{
				throw new FlowException("Configuration Registry is not initialized yet");
			}

			Save<ConfigurationPipeline>(_pipeline);
			Save<ConfigurationUser>(_user);

			foreach (var (path, project) in _projects)
			{
				Save<ConfigurationProject>(project);
			}
		}

		public void AddProject(string path)
		{
			if (_pipeline == null || _user == null || _projects == null)
			{
				throw new FlowException("Configuration Registry is not initialized yet");
			}

			path = Paths.Sanitize(path);
			if (IsTrackedProject(path))
			{
				return;
			}

			var project = LoadOrCreate<ConfigurationProject>(path);

			_projects.Add(path, project);
			_user.projects.Add(path);

			OnProjectsChanged?.Invoke(project, true);

			SetActiveProject(path);
		}

		public void RemoveProject(string path)
		{
			if (_pipeline == null || _user == null || _projects == null)
			{
				throw new FlowException("Configuration Registry is not initialized yet");
			}

			path = Paths.Sanitize(path);
			if (!IsTrackedProject(path))
			{
				return;
			}

			var project = GetProject(path);
			if (project == Project)
			{
				SetActiveProject(string.Empty);
			}

			_projects.Remove(path);
			_user.projects.Remove(path);

			OnProjectsChanged?.Invoke(project, false);
		}

		public IConfigurationProject? GetProject(string path)
		{
			if (_pipeline == null || _user == null || _projects == null)
			{
				throw new FlowException("Configuration Registry is not initialized yet");
			}

			path = Paths.Sanitize(path);
			return _projects.TryGetValue(path, out var project) ? project : null;
		}

		public void SetActiveProject(string path, bool force = false)
		{
			if (_pipeline == null || _user == null || _projects == null)
			{
				throw new FlowException("Configuration Registry is not initialized yet");
			}

			path = Paths.Sanitize(path);
			if (!string.IsNullOrEmpty(path) && !IsTrackedProject(path))
			{
				throw new ArgumentException($"Untracked project {path}");
			}

			if (path == _user.active && !force)
			{
				return;
			}

			_user.active = path;

			OnProjectChanged?.Invoke(Project);
		}

		public bool IsTrackedProject(string path)
		{
			if (_pipeline == null || _user == null || _projects == null)
			{
				throw new FlowException("Configuration Registry is not initialized yet");
			}

			path = Paths.Sanitize(path);
			return _projects.ContainsKey(path);
		}

		private static T Create<T>(string root) where T : Configuration
		{
			string path = GetConfigPath<T>(root);
			T config = Reflection.CreateWithDefaultParameters<T>();

			config.root = root;

			return config;
		}

		private static T? TryLoad<T>(string root) where T : Configuration
		{
			string path = GetConfigPath<T>(root);
			T? config = Yaml.Deserialize<T>(path);

			if (config != null)
			{
				config.root = root;
			}

			return config;
		}

		private static T LoadOrCreate<T>(string root) where T : Configuration
		{
			return TryLoad<T>(root) ?? Create<T>(root);
		}

		private static T Load<T>(string root) where T : Configuration
		{
			T? config = TryLoad<T>(root);
			if (config == null)
			{
				throw new Exception($"Failed to load {typeof(T).Name} file at {root}");
			}

			return config;
		}

		private static void Save<T>(T? config) where T : Configuration
		{
			if (config == null)
			{
				return;
			}

			string path = GetConfigPath<T>(config);
			Yaml.Serialize<T>(path, config);
		}

		public static string GetConfigPath<T>(T config) where T : Configuration
			=> GetConfigPath<T>(config.Root);
		public static string GetConfigPath<T>(string root) where T : Configuration
		{
			string name = typeof(T).Name.Substring(typeof(Configuration).Name.Length);
			return Path.Combine(root, nameof(Paths.Configs), "Pipeline", $"{name}.pipeline");
		}
	}
}
