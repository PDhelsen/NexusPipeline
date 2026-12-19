using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusPipeline.Common.Commands.Generate
{
	public class BuildArgs : CommandArgs
	{
		[CommandArgument] public BuildTool Tool { get; init; } = BuildTool.MSBuild;
		[CommandArgument] public BuildPlatform Platform { get; init; } = BuildPlatform.AnyCPU;
		[CommandArgument] public BuildConfig Configuration { get; init; } = BuildConfig.Release;
	}

	[Command("generate.build")]
	public class Build : Command<DefaultResult, BuildArgs>
	{
		private readonly IProcess _process;
		private readonly IConfigurations _configurations;

		public Build(IProcess process, IConfigurations configurations)
		{
			_process = process;
			_configurations = configurations;
		}

		protected override async Task<DefaultResult> Execute(ExecutorContext context, BuildArgs? args)
		{
			if (args == null || context.Project == null || !context.User.Programs.TryGetValue(args.Tool.ToString(), out var program))
			{
				context.RecordMessage("Invalid build arguments or project or build tool not found");
				return new DefaultResult
				{
					Status = Status.NotStarted,
					ExitCode = ExitCode.Error
				};
			}

			ProcessInfo info = new ProcessInfo
			{
				Command = program,
				Arguments = GenereRestoreCommand(context, args),
				NoWindow = true,
				Wait = true,
				RedirectOutput = true,
			};

			var result = await _process.Execute(info, context.Project, context.GetCancellable());
			var status = result.ExitCode.GetRelatedStatus();

			if (status != Status.Succeeded)
			{
				return new DefaultResult
				{
					Status = status,
					ExitCode = result.ExitCode
				};
			}

			info = new ProcessInfo
			{
				Command = program,
				Arguments = GenereBuildCommand(context, args),
				NoWindow = true,
				Wait = true,
				RedirectOutput = true,
			};

			result = await _process.Execute(info, context.Project, context.GetCancellable());
			status = result.ExitCode.GetRelatedStatus();

			_configurations.SetActiveProject(context.Project.Root, true); // Force reload extension dll

			return new DefaultResult
			{
				Status = status,
				ExitCode = result.ExitCode
			};
		}

		private string GenereRestoreCommand(ExecutorContext context, BuildArgs args)
		{
			switch (args.Tool)
			{
				case BuildTool.MSBuild:
					return $"\"{Path.Combine(context.Paths.Root, $"{context.Project!.Name}.sln")}\" /t:Restore /p:Platform=\"{args.Platform.PlatformName()}\" /p:Configuration=\"{args.Configuration}\"";

				case BuildTool.DotNet:
					return $"restore \"{Path.Combine(context.Paths.Root, $"{context.Project!.Name}.sln")}\" -p:Platform=\"{args.Platform.PlatformName()}\" -p:Configuration=\"{args.Configuration}\"";
			}

			return string.Empty;
		}

		private string GenereBuildCommand(ExecutorContext context, BuildArgs args)
		{
			switch (args.Tool)
			{
				case BuildTool.MSBuild:
					return $"\"{Path.Combine(context.Paths.Root, $"{context.Project!.Name}.sln")}\" /t:Build /p:Platform=\"{args.Platform.PlatformName()}\" /p:Configuration=\"{args.Configuration}\"";

				case BuildTool.DotNet:
					return $"build \"{Path.Combine(context.Paths.Root, $"{context.Project!.Name}.sln")}\" -p:Platform=\"{args.Platform.PlatformName()}\" -p:Configuration=\"{args.Configuration}\"";
			}

			return string.Empty;
		}
	}
}
