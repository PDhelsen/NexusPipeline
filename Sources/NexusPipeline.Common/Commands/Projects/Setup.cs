using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using System.IO.Compression;

namespace NexusPipeline.Common.Commands.Projects
{
	public class SetupArgs : CommandArgs
	{
		[CommandArgument] public string Projects { get; init; } = string.Empty;
		[CommandArgument] public bool CloneNexusProject { get; init; } = false;
		[CommandArgument] public string Git { get; init; } = string.Empty;
		[CommandArgument] public string MSBuild { get; init; } = string.Empty;
		[CommandArgument] public string DotNet { get; init; } = string.Empty;
		[CommandArgument] public string Premake { get; init; } = string.Empty;
		[CommandArgument] public string Python { get; init; } = string.Empty;
	}

	[Command("project.setup")]
	public class Setup : CommandWorkflow<DefaultResult, SetupArgs>
	{
		private readonly IConfigurations _configurations;

		private IReadOnlyCollection<string> _paths;
		private string _installs;

		public Setup(IExecutor executor, IConfigurations configurations) : base(executor) 
		{
			_configurations = configurations;

			_paths = Array.Empty<string>();
			_installs = string.Empty;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, SetupArgs? args)
		{
			if (args == null)
			{
				context.RecordMessage("Invalid setup arguments");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			if (!string.IsNullOrEmpty(args.Projects))
			{
				if (args.CloneNexusProject)
				{
					await Clone(Path.Combine(args.Projects, "NexusFramework"), "https://github.com/PDhelsen/NexusFramework.git", context.GetCancelToken(), context.GetExecutionToken());
					await Clone(Path.Combine(args.Projects, "NexusEngine"), "https://github.com/PDhelsen/NexusEngine.git", context.GetCancelToken(), context.GetExecutionToken());
					await Clone(Path.Combine(args.Projects, "NexusSandbox"), "https://github.com/PDhelsen/NexusSandbox.git", context.GetCancelToken(), context.GetExecutionToken());
					await Clone(Path.Combine(args.Projects, "NexusPipeline"), "https://github.com/PDhelsen/NexusPipeline.git", context.GetCancelToken(), context.GetExecutionToken());
				}

				foreach (var project in Directory.EnumerateDirectories(args.Projects))
				{
					_configurations.AddProject(project);
				}
			}

			var user = _configurations.User as ConfigurationUser;
			if (user != null)
			{
				_installs = context.Pipeline.Installs;
				_paths = GatherSearchPaths(_installs);

				await Find(user, nameof(SetupArgs.Git), args.Git, FindGit, context.GetCancelToken());
				await Find(user, nameof(SetupArgs.DotNet), args.DotNet, FindDotNet, context.GetCancelToken());
				await Find(user, nameof(SetupArgs.MSBuild), args.MSBuild, FindMSBuild, context.GetCancelToken());
				await Find(user, nameof(SetupArgs.Premake), args.Premake,FindPremake, context.GetCancelToken());
				await Find(user, nameof(SetupArgs.Python), args.Python, FindPython, context.GetCancelToken());
			}

			_configurations.Save();

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task<string> FindGit(CancellationToken cancelToken)
		{
			foreach (var p in _paths)
			{
				cancelToken.ThrowIfCancellationRequested();

				var path = Path.Combine(p, "Git", "cmd", "git.exe");
				if (File.Exists(path))
				{
					return Task.FromResult(path);
				}
			}

			return Task.FromResult(string.Empty);
		}

		private Task<string> FindDotNet(CancellationToken cancelToken)
		{
			foreach (var p in _paths)
			{
				cancelToken.ThrowIfCancellationRequested();

				var path = Path.Combine(p, "dotnet", "dotnet.exe");
				if (File.Exists(path))
				{
					return Task.FromResult(path);
				}
			}

			return Task.FromResult(string.Empty);
		}

		private Task<string> FindMSBuild(CancellationToken cancelToken)
		{
			foreach (var p in _paths)
			{
				cancelToken.ThrowIfCancellationRequested();

				var path = Path.Combine(p, "Microsoft Visual Studio");
				if (!Directory.Exists(path))
				{
					continue;
				}

				foreach (var year in Directory.EnumerateDirectories(path))
				{
					foreach (var version in Directory.EnumerateDirectories(year))
					{ 
						path = Path.Combine(version, "MSBuild", "Current", "Bin", "MSBuild.exe");
						if (File.Exists(path))
						{
							return Task.FromResult(path);
						}
					}
				}
			}

			return Task.FromResult(string.Empty);
		}

		private Task<string> FindPython(CancellationToken cancelToken)
		{
			foreach (var p in _paths)
			{
				cancelToken.ThrowIfCancellationRequested();

				var subfolder = Path.Combine(p, "Python");
				subfolder = Directory.Exists(subfolder) ? subfolder : p;

				foreach (var folder in Directory.EnumerateDirectories(subfolder))
				{
					var path = Path.Combine(folder, "python.exe");
					if (File.Exists(path))
					{
						return Task.FromResult(path);
					}
				}
			}

			return Task.FromResult(string.Empty);
		}

		private Task<string> FindPremake(CancellationToken cancelToken)
		{
			return Download("https://github.com/premake/premake-core/releases/download/v5.0.0/premake-5.0.0-windows.zip",
				Path.Combine(_installs, "Premake"),
				"premake.zip",
				"premake5.exe",
				cancelToken);
		}

		#region Utils

		public Task<ExecutorResult> Clone(string path, string repository, CancellationToken cancelToken, ExecutorToken executionToken)
		{
			return _executor.Execute($"git.clone -path {path} -repository {repository}", cancelToken, executionToken);
		}

		private IReadOnlyCollection<string> GatherSearchPaths(params string[] additionalPaths)
		{
			List<string> paths = new List<string>();

			var envs = Environment.GetEnvironmentVariable("PATH");
			if (!string.IsNullOrWhiteSpace(envs))
			{
				foreach (var env in envs.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
				{
					if (Directory.Exists(env))
					{
						paths.Add(env);
					}
				}
			}

			string path = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
			if (Directory.Exists(path))
			{
				paths.Add(path);
			}
			path = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
			if (Directory.Exists(path))
			{
				paths.Add(path);
			}
			path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs");
			if (Directory.Exists(path))
			{
				paths.Add(path);
			}

			foreach (var add in additionalPaths)
			{
				if (Directory.Exists(add))
				{
					paths.Add(add);
				}
			}

			return paths;
		}

		private async Task Find(ConfigurationUser config, string key, string path, Func<CancellationToken, Task<string>> fallback, CancellationToken cancelToken)
		{
			if (config.programs.TryGetValue(key, out var stored) && File.Exists(stored))
			{
				return;
			}

			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				config.programs[key] = path;
				return;
			}

			var found = await fallback(cancelToken);
			if (!string.IsNullOrEmpty(found))
			{
				config.programs[key] = found;
				return;
			}
		}

		private async Task<string> Download(string url, string folderPath, string archiveName, string executableName, CancellationToken cancellationToken)
		{
			Directory.CreateDirectory(folderPath);
			string archivePath = Path.Combine(folderPath, archiveName);
			string executablePath = Path.Combine(folderPath, executableName);

			try
			{
				using var client = new HttpClient();
				using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

				response.EnsureSuccessStatusCode();
				await using (var file = File.Create(archivePath))
				{
					await response.Content.CopyToAsync(file, cancellationToken);
				}

				using var archive = ZipFile.OpenRead(archivePath);
				var entry = archive.Entries.FirstOrDefault(e => string.Equals(e.FullName, executableName, StringComparison.OrdinalIgnoreCase));
				if (entry == null)
				{
					throw new InvalidDataException("Executable not found in archive.");
				}

				await using (var input = entry.Open())
				{
					await using (var output = File.Create(executablePath))
					{
						await input.CopyToAsync(output, cancellationToken);
					}
				}

				return executablePath;
			}
			catch
			{
				if (File.Exists(archivePath))
					File.Delete(archivePath);
				if (File.Exists(executablePath))
					File.Delete(executablePath);

				return string.Empty;
			}
		}

		#endregion
	}
}
