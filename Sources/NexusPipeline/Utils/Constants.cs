namespace NexusPipeline.Utils
{
	public static class Constants
	{
		public const int ExitCodeSuccess = 0;
		public const int ExitCodeError = -1;
		public const int ExitCodeCancel = 130;

		public static readonly string RootDirectory = FindRootDirectory();

		private static string FindRootDirectory()
		{
			DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

			while (directory != null)
			{
				using var paths = new Paths(directory.FullName);

				if (paths.IsValid())
				{
					return directory.FullName;
				}

				directory = directory.Parent;
			}

			throw new DirectoryNotFoundException("Failed to locate the Nexus installation directory.");
		}
	}
}
