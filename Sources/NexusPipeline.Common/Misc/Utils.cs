using static NexusPipeline.Misc.Parser;

namespace NexusPipeline.Common.Misc
{
	public static class Utils
	{
		public static string SanitizePath(string? path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}

			return path = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		}

		public static async Task CopyDirectory(string source, string destination, bool overwrite = true, CancellationToken cancel = default, Func<string, bool>? filter = null)
		{
			if (!Directory.Exists(source))
			{
				throw new ArgumentException(source);
			}

			Directory.CreateDirectory(destination);

			foreach (var path in Directory.EnumerateDirectories(source, "*", SearchOption.AllDirectories))
			{
				cancel.ThrowIfCancellationRequested();
				if (filter != null && !filter(path))
				{
					continue;
				}

				string relativePath = Path.GetRelativePath(source, path);
				string destinationPath = Path.Combine(destination, relativePath);

				Directory.CreateDirectory(destinationPath);
			}

			foreach (var path in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
			{
				cancel.ThrowIfCancellationRequested();
				if (filter != null && !filter(path))
				{
					continue;
				}

				string relativePath = Path.GetRelativePath(source, path);
				string destinationPath = Path.Combine(destination, relativePath);

				Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);

				using var input = new FileStream(
					path,
					FileMode.Open,
					FileAccess.Read,
					FileShare.Read,
					bufferSize: 81920,
					options: FileOptions.Asynchronous | FileOptions.SequentialScan);

				using var ouput = new FileStream(
					destinationPath,
					overwrite ? FileMode.Create : FileMode.CreateNew,
					FileAccess.Write,
					FileShare.None,
					bufferSize: 81920,
					options: FileOptions.Asynchronous | FileOptions.SequentialScan);

				await input.CopyToAsync(ouput, cancel);
			}
		}

		public static async Task CopyDirectoryContent(string source, string destination, bool overwrite = true, CancellationToken cancel = default, Func<string, bool>? filterDirectory = null, Func<string, bool>? filterFile = null)
		{
			foreach (var directory in Directory.EnumerateDirectories(source))
			{
				if (filterDirectory != null && !filterDirectory(directory))
				{
					continue;
				}

				foreach (var file in Directory.EnumerateFiles(directory))
				{
					var fileName = Path.GetFileName(file);
					if (filterFile != null && !filterFile(file))
					{
						continue;
					}

					using var input = new FileStream(
						file,
						FileMode.Open,
						FileAccess.Read,
						FileShare.Read,
						bufferSize: 81920,
						options: FileOptions.Asynchronous | FileOptions.SequentialScan);

					using var ouput = new FileStream(
						Path.Combine(destination, fileName),
						overwrite ? FileMode.Create : FileMode.CreateNew,
						FileAccess.Write,
						FileShare.None,
						bufferSize: 81920,
						options: FileOptions.Asynchronous | FileOptions.SequentialScan);

					await input.CopyToAsync(ouput, cancel);
				}
			}
		}

		public static string FindFolder(string root, Func<string, bool> lookup)
		{
			foreach (var path in Directory.EnumerateDirectories(root, "*", SearchOption.AllDirectories))
			{
				if (lookup(path))
				{
					return path;
				}
			}

			return string.Empty;
		}

		public static void AddToEnv(string key, string path, EnvironmentVariableTarget target = EnvironmentVariableTarget.User)
		{
			path = SanitizePath(path);
			Environment.SetEnvironmentVariable(key, path, target);
		}

		public static void AddToPath(string path, EnvironmentVariableTarget target = EnvironmentVariableTarget.User)
		{
			path = SanitizePath(path);
			string current = Environment.GetEnvironmentVariable("PATH", target) ?? string.Empty;
			var paths = current.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
			if (!paths.Any(p => string.Equals(SanitizePath(p.Trim()), path, StringComparison.OrdinalIgnoreCase)))
			{
				Environment.SetEnvironmentVariable("PATH", string.Join(Path.PathSeparator, paths.Append(path)), target);
			}
		}
	}
}
