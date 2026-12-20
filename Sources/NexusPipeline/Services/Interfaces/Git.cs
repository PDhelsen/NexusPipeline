using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Configuration;
using NexusPipeline.Misc;

namespace NexusPipeline.Services.Interfaces
{
	public enum GitFileState
	{
		Ignored, Added, Removed, Modified
	}

	public interface IGit
	{
		public Task<bool> Commit(IConfigurationProject? project, string? message, IEnumerable<string>? files = null, bool amend = false, CancellationToken cancelToken = default);
		public Task<bool> Reset(IConfigurationProject? project, IEnumerable<string>? files = null, CancellationToken cancelToken = default);
		public Task<bool> Status(IConfigurationProject? project, Dictionary<string, GitFileState> files, CancellationToken cancelToken = default);
		public Task<bool> Diff(IConfigurationProject? project, IEnumerable<string> files, CancellationToken cancelToken = default);
		public Task<bool> Clone(string path, string repository, CancellationToken cancelToken = default);
	}

	[Service(ServiceLifetime.Singleton, typeof(IGit))]
	public class Git : IGit
	{
		private readonly IProcess _proces;
		private readonly IConfigurations _configurations;

		public Git(IProcess proces, IConfigurations configurations)
		{
			_proces = proces;
			_configurations = configurations;
		}

		public async Task<bool> Commit(IConfigurationProject? project, string? message, IEnumerable<string>? files = null, bool amend = false, CancellationToken cancelToken = default)
		{
			if (string.IsNullOrWhiteSpace(message))
			{
				return false;
			}

			var selectedFiles = files?.ToArray() ?? [];

			var resetArgument = "reset";
			var reset = await Run(resetArgument, project, cancelToken);
			if (reset.ExitCode != ExitCode.Success)
			{
				return false;
			}

			var addArgument = selectedFiles.Length == 0 ? "add -A" : $"add -- {string.Join(" ", selectedFiles.Select(Utils.Quote))}";
			var add = await Run(addArgument, project, cancelToken);
			if (add.ExitCode != ExitCode.Success)
			{
				return false;
			}

			var commitArgument = "commit";
			if (amend)
			{
				commitArgument += " --amend";
			}
			commitArgument += $" -m {Utils.Quote(message)}";
			var commit = await Run(commitArgument, project, cancelToken);
			if (commit.ExitCode != ExitCode.Success)
			{
				return false;
			}

			return true;
		}

		public async Task<bool> Reset(IConfigurationProject? project, IEnumerable<string>? files = null, CancellationToken cancelToken = default)
		{
			var selectedFiles = files?.ToArray() ?? [];

			var resetArgument = selectedFiles.Length == 0 ? $"reset --hard HEAD" : $"restore --source=HEAD --staged --worktree -- {string.Join(" ", selectedFiles.Select(Utils.Quote))}";
			var reset = await Run(resetArgument, project, cancelToken);
			if (reset.ExitCode != ExitCode.Success)
			{
				return false;
			}

			return true;
		}

		public async Task<bool> Status(IConfigurationProject? project, Dictionary<string, GitFileState> files, CancellationToken cancelToken = default)
		{
			var selectedFiles = files.Keys?.ToArray() ?? [];

			var statusArgument = "status --porcelain=v1 --untracked-files=all";
			if (selectedFiles.Length > 0)
			{
				statusArgument += $" -- {string.Join(" ", selectedFiles.Select(Utils.Quote))}";
			}
			var status = await Run(statusArgument, project, cancelToken);
			if (status.ExitCode != ExitCode.Success)
			{
				return false;
			}

			files.Clear();
			foreach (var line in status.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
			{
				if (line.Length < 4)
				{
					continue;
				}

				var state = line[..2];
				var path = line[3..].TrimEnd('\r');
				int renameIndex = path.IndexOf(" -> ", StringComparison.Ordinal);
				if (renameIndex >= 0)
				{
					path = path[(renameIndex + 4)..];
				}

				files[path] = ParseState(state);
			}

			return true;
		}

		public async Task<bool> Diff(IConfigurationProject? project, IEnumerable<string> files, CancellationToken cancelToken = default)
		{
			var selectedFiles = files.ToArray();
			if (selectedFiles.Length == 0)
			{
				return false;
			}

			var diffArgument = "diff";
			diffArgument += $" -- {string.Join(" ", selectedFiles.Select(Utils.Quote))}";
			var diff = await Run(diffArgument, project, cancelToken);
			if (diff.ExitCode != ExitCode.Success)
			{
				return false;
			}

			return true;
		}

		public async Task<bool> Clone(string path, string repository, CancellationToken cancelToken = default)
		{
			if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(repository))
			{
				return false;
			}

			path = Path.GetFullPath(path);
			if (Directory.Exists(path) && Directory.GetFileSystemEntries(path).Length != 0)
			{
				return false;

			}

			var cloneArgument = $"clone --recurse-submodules {Utils.Quote(repository)} {Utils.Quote(path)}";
			var clone = await Run(cloneArgument, null, cancelToken);
			if (clone.ExitCode != ExitCode.Success)
			{
				return false;
			}

			return true;
		}

		private Task<ProcessResult> Run(string arguments, IConfigurationProject? project, CancellationToken cancelToken)
		{
			if (!_configurations.User.Programs.TryGetValue("Git", out var git))
			{
				return Task.FromResult(new ProcessResult
				{
					ExitCode = ExitCode.Error,
					Output = string.Empty
				});
			}

			ProcessInfo info = new ProcessInfo
			{
				Command = git,
				Arguments = arguments,
				NoWindow = true,
				Wait = true,
				RedirectOutput = true,
				Accumulate = true,
			};

			return _proces.Execute(info, project, cancelToken);
		}

		private static GitFileState ParseState(string state)
		{
			if (state.Contains('D'))
				return GitFileState.Removed;

			if (state.Contains('A') || state == "??")
				return GitFileState.Added;

			return GitFileState.Modified;
		}
	}
}
