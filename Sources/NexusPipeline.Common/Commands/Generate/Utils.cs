namespace NexusPipeline.Common.Commands.Generate
{
	public enum BuildConfig
	{
		Debug, Release, Distrib
	}

	public enum BuildPlatform
	{
		Any, Win64, Win64Editor
	}

	public static class Utils
	{
		public const string DefaultIde = "vs2022";
		public const string DefaultRegexCode = @"\.(h|hpp|cc|cpp|cs|xaml|xaml\.cs|py|natvis)$";
		public const string DefaultRegexBinaries = @"\.(exe|dll|lib|deps\.json|runtimeconfig\.json)$";

		public static readonly string[] BuildConfigs = Enum.GetNames(typeof(BuildConfig));
		public static readonly string[] BuildPlatforms = Enum.GetNames(typeof(BuildPlatform));

		public static string BuildName(string name, BuildConfig configuration, BuildPlatform platform)
		{
			return $"{name}_{platform}_{configuration}";
		}

		public static bool MatchBuildName(string name)
		{
			var parts = name.Split('_');

			if (parts.Length is < 2 or > 3)
			{
				return false;
			}

			if (string.IsNullOrWhiteSpace(parts[0]))
			{
				return false;
			}

			if (parts.Length == 2)
			{
				return Check<BuildConfig>(parts[1]);
			}

			return Check<BuildPlatform>(parts[1])
				&& Check<BuildConfig>(parts[2]);

			static bool Check<T>(string value) where T : struct, Enum
			{
				return Enum.TryParse<T>(value, false, out var result)
					&& Enum.IsDefined(typeof(T), result);
			}
		}
	}
}
