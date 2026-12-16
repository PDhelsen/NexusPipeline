namespace NexusPipeline.Misc
{
	public class Paths : IDisposable
	{
		public static readonly string InstallDirectory = FindRoot(AppContext.BaseDirectory);

		public string Root { get; }
		public string Assets { get; }
		public string Configs { get; }
		public string Libraries { get; }
		public string Resources { get; }
		public string Scripts { get; }
		public string Sources { get; }
		public string Builds { get; }
		public string Cooked { get; }
		public string Saved { get; }
		public string Temp { get; }

		private bool _tempCreated;

		public Paths(string root, bool create = false)
		{
			Root = root;
			Assets = Path.Combine(Root, nameof(Assets));
			Configs = Path.Combine(Root, nameof(Configs));
			Libraries = Path.Combine(Root, nameof(Libraries));
			Resources = Path.Combine(Root, nameof(Resources));
			Scripts = Path.Combine(Root, nameof(Scripts));
			Sources = Path.Combine(Root, nameof(Sources));

			Builds = Path.Combine(Root, nameof(Builds).ToLower());
			Cooked = Path.Combine(Root, nameof(Cooked).ToLower());
			Saved = Path.Combine(Root, nameof(Saved).ToLower());
			Temp = Path.Combine(Root, nameof(Temp).ToLower());

			if (create)
			{
				Create();
			}
		}

		public void Dispose()
		{
			if (_tempCreated && Directory.Exists(Temp))
			{
				Directory.Delete(Temp, true);
			}
		}

		public bool IsValid()
		{
			return Directory.Exists(Root)
				&& Directory.Exists(Assets)
				&& Directory.Exists(Configs)
				&& Directory.Exists(Libraries)
				&& Directory.Exists(Resources)
				&& Directory.Exists(Scripts)
				&& Directory.Exists(Sources);
		}

		public void Create(bool persistent = false, bool transient = true)
		{
			if (persistent)
			{
				Directory.CreateDirectory(Root);

				Directory.CreateDirectory(Assets);
				Directory.CreateDirectory(Configs);
				Directory.CreateDirectory(Libraries);
				Directory.CreateDirectory(Resources);
				Directory.CreateDirectory(Scripts);
				Directory.CreateDirectory(Sources);
			}

			if (transient && Directory.Exists(Root))
			{
				Directory.CreateDirectory(Builds);
				Directory.CreateDirectory(Cooked);
				Directory.CreateDirectory(Saved);

				if (!Directory.Exists(Temp))
				{
					Directory.CreateDirectory(Temp);
					_tempCreated = true;
				}
			}
		}

		public static string FindRoot(string path)
		{
			DirectoryInfo? directory = new DirectoryInfo(path);

			while (directory != null)
			{
				if (IsRoot(directory.FullName))
				{
					return directory.FullName;
				}

				directory = directory.Parent;
			}

			throw new DirectoryNotFoundException("Failed to locate the Nexus installation directory.");
		}

		public static bool IsRoot(string path)
		{
			using var paths = new Paths(path);
			return paths.IsValid();
		}

		public static string Sanitize(string path)
		{
			return SanitizeOs(path).Replace("\\", "/");
		}

		public static string SanitizeOs(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}

			return path = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		}
	}
}
