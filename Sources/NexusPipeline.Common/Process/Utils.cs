using NexusPipeline.Execution;
using NexusPipeline.Utils;
using static NexusPipeline.Utils.Parser;

namespace NexusPipeline.Common.Process
{
	public static class ProcessUtils
	{
		public const string EnvironmentPipeline = "NEXUS_PIPELINE";
		public const string EnvironmentFramework = "NEXUS_FRAMEWORK";
		public const string EnvironmentEngine = "NEXUS_ENGINE";
		public const string EnvironmentProject = "NEXUS_PROJECT";

		public static string ResolveWorkingDir(ExecutorContext context, string? directory = null)
		{
			return !string.IsNullOrEmpty(directory) ? directory :
				context.Project != null ? context.Project.Root :
				Paths.WorkingDirectory;
		}

		public static void InjectDefaultEnvironment(ExecutorContext context, Dictionary<string, string> environments)
		{
			environments.TryAdd(EnvironmentPipeline, context.Pipeline.Root);
			environments.TryAdd(EnvironmentFramework, context.Pipeline.Framework);
			environments.TryAdd(EnvironmentEngine, context.Pipeline.Engine);
			environments.TryAdd(EnvironmentProject, context.Project?.Root ?? string.Empty);
		}

		public static string ReplaceTokens(string text, IReadOnlyDictionary<string, string> environments)
		{
			foreach (var (key, value) in environments)
			{
				text = text.Replace(key, value);
			}

			return text;
		}
	}
}
