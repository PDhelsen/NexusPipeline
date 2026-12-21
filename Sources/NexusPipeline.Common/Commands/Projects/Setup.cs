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
		[CommandArgument] public bool CloneNexusProject { get; init; } = true;
		[CommandArgument] public string Git { get; init; } = string.Empty;
		[CommandArgument] public string MSBuild { get; init; } = string.Empty;
		[CommandArgument] public string DotNet { get; init; } = string.Empty;
		[CommandArgument] public string Premake { get; init; } = string.Empty;
		[CommandArgument] public string Python { get; init; } = string.Empty;
		[CommandArgument] public bool AddToPath { get; init; } = true;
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
					await Clone(context, Path.Combine(args.Projects, "NexusFramework"), "https://github.com/PDhelsen/NexusFramework.git");
					await Clone(context, Path.Combine(args.Projects, "NexusEngine"), "https://github.com/PDhelsen/NexusEngine.git");
					await Clone(context, Path.Combine(args.Projects, "NexusSandbox"), "https://github.com/PDhelsen/NexusSandbox.git");
					await Clone(context, Path.Combine(args.Projects, "NexusPipeline"), "https://github.com/PDhelsen/NexusPipeline.git");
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
				_paths = GatherSearchPaths(context);

				await Find(context, nameof(SetupArgs.Git), args.Git, FindGit);
				await Find(context, nameof(SetupArgs.DotNet), args.DotNet, FindDotNet);
				await Find(context, nameof(SetupArgs.MSBuild), args.MSBuild, FindMSBuild);
				await Find(context, nameof(SetupArgs.Premake), args.Premake,FindPremake);
				await Find(context, nameof(SetupArgs.Python), args.Python, FindPython);
			}

			if (args.AddToPath)
			{
				Misc.Utils.AddToPath(context.Pipeline.Root);
			}

			_configurations.Save();

			return new DefaultResult
			{
				Status = Status.Succeeded,
				ExitCode = ExitCode.Success
			};
		}

		private Task<string> FindGit(ExecutorContext context)
		{
			foreach (var p in _paths)
			{
				context.CheckCancelToken();

				var path = Path.Combine(p, "Git", "cmd", "git.exe");
				if (File.Exists(path))
				{
					return Task.FromResult(path);
				}
			}

			return Task.FromResult(string.Empty);
		}

		private Task<string> FindDotNet(ExecutorContext context)
		{
			foreach (var p in _paths)
			{
				context.CheckCancelToken();

				var path = Path.Combine(p, "dotnet", "dotnet.exe");
				if (File.Exists(path))
				{
					return Task.FromResult(path);
				}
			}

			return Task.FromResult(string.Empty);
		}

		private Task<string> FindMSBuild(ExecutorContext context)
		{
			foreach (var p in _paths)
			{
				context.CheckCancelToken();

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

		private Task<string> FindPython(ExecutorContext context)
		{
			foreach (var p in _paths)
			{
				context.CheckCancelToken();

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

		private Task<string> FindPremake(ExecutorContext context)
		{
			return Download(context,
				"https://github.com/premake/premake-core/releases/download/v5.0.0/premake-5.0.0-windows.zip",
				Path.Combine(_installs, "Premake"),
				"premake.zip",
				"premake5.exe");
		}

		#region Utils

		public Task<ExecutorResult> Clone(ExecutorContext context, string path, string repository)
		{
			return _executor.Execute($"git.clone -path {path} -repository {repository}", context.GetCancelToken(), context.GetExecutionToken());
		}

		private IReadOnlyCollection<string> GatherSearchPaths(ExecutorContext context)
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
			path = context.Pipeline.Installs;
			if (Directory.Exists(path))
			{
				paths.Add(path);
			}

			return paths;
		}

		private async Task Find(ExecutorContext context, string key, string path, Func<ExecutorContext, Task<string>> fallback)
		{
			if (context.User is not ConfigurationUser config)
			{
				return;
			}

			if (config.programs.TryGetValue(key, out var stored) && File.Exists(stored))
			{
				return;
			}

			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				config.programs[key] = path;
				return;
			}

			var found = await fallback(context);
			if (!string.IsNullOrEmpty(found))
			{
				config.programs[key] = found;
				return;
			}
		}

		private async Task<string> Download(ExecutorContext context, string url, string folderPath, string archiveName, string executableName)
		{
			Directory.CreateDirectory(folderPath);
			string archivePath = Path.Combine(folderPath, archiveName);
			string executablePath = Path.Combine(folderPath, executableName);

			try
			{
				using var client = new HttpClient();
				using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, context.GetCancelToken());

				response.EnsureSuccessStatusCode();
				await using (var file = File.Create(archivePath))
				{
					await response.Content.CopyToAsync(file, context.GetCancelToken());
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
						await input.CopyToAsync(output, context.GetCancelToken());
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
