namespace NexusPipeline.Common.Common
{
	public static class Utils
	{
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
	}
}
