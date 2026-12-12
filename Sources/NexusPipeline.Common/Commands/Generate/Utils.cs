namespace NexusPipeline.Common.Commands.Generate
{
	public enum BuildTool
	{
		MSBuild, DotNet
	}

	public enum BuildConfig
	{
		Debug, Release, Distrib
	}

	public enum BuildPlatform
	{
		AnyCPU, Win64, Win64Editor
	}

	public static class Utils
	{
		public const string Separator = "_";

		public const string DefaultIde = "vs2022";
		public const string DefaultRegexCode = @"\.(h|hpp|cc|cpp|cs|xaml|xaml\.cs|py|natvis)$";
		public const string DefaultRegexBinaries = @"\.(exe|dll|lib|deps\.json|runtimeconfig\.json)$";

		public static readonly string[] BuildConfigs = Enum.GetNames(typeof(BuildConfig));
		public static readonly string[] BuildPlatforms = Enum.GetNames(typeof(BuildPlatform));

		public static bool Match<T>(string name, T filter) where T : struct, Enum
		{
			var parts = name.Split(Separator);
			foreach (var part in parts)
			{
				if (Check(part))
				{
					return true;
				}
			}

			return false;

			bool Check(string value) =>
				Enum.TryParse<T>(value, false, out T result) && Enum.IsDefined(typeof(T), result) && result.Equals(filter);
		}

		public static string BuildName(string name, BuildPlatform platform, BuildConfig configuration)
		{
			return $"{name}{Separator}{platform}{Separator}{configuration}";
		}

		public static string PlatformName(this BuildPlatform platform)
		{
			if (platform == BuildPlatform.AnyCPU)
			{
				return "Any CPU";
			}

			return platform.ToString();
		}

		public static string FindDependency(string root, string name, BuildPlatform platform, BuildConfig configuration)
		{
			var dependency = Misc.Utils.FindFolder(root, p => p == BuildName(name, platform, configuration));
			if (string.IsNullOrEmpty(dependency) && platform == BuildPlatform.Win64Editor)
			{
				dependency = Misc.Utils.FindFolder(root, p => p == BuildName(name, BuildPlatform.Win64, configuration));
			}
			return dependency;
		}
	}
}
