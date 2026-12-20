using NexusPipeline.Misc;
using System.Text.RegularExpressions;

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

		public static string FindDependency(string installs, string dependency, BuildPlatform platform, BuildConfig configuration)
		{
			List<string> folders = new();
			folders.Add(BuildName(dependency, platform, configuration));
			if (platform == BuildPlatform.Win64Editor)
			{
				folders.Add(BuildName(dependency, BuildPlatform.Win64, configuration));
			}

			foreach (var install in Directory.EnumerateDirectories(installs))
			{
				var binaries = Path.Combine(install, "builds");
				if (!Directory.Exists(binaries))
				{
					continue;
				}

				foreach (var folder in folders)
				{
					var path = Misc.Utils.FindFolder(binaries, p => Path.GetFileNameWithoutExtension(p) == folder);
					if (!string.IsNullOrEmpty(path))
					{
						return path;
					}
				}
			}
			
			return string.Empty;
		}

		public static async Task<bool> ResolveDependencies(string path, string installs, string dependencies, BuildPlatform platform, BuildConfig configuration, CancellationToken cancelToken)
		{
			bool missing = false;
			foreach (var dependency in Parser.ParseCommandArgArray(dependencies))
			{
				var d = FindDependency(installs, dependency, platform, configuration);
				if (!string.IsNullOrEmpty(d))
				{
					await Misc.Utils.CopyDirectory(d, path, cancelToken: cancelToken, filter: p => Regex.IsMatch(p, DefaultRegexBinaries));
				}
				else
				{
					missing = true;
				}
			}

			return missing;
		}
	}
}
