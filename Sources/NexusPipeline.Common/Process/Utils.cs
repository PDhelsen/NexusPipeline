using NexusPipeline.Execution;

namespace NexusPipeline.Common.Process
{
	public static class ProcessUtils
	{
		public const string EnvironmentPipeline = "NEXUS_PIPELINE";
		public const string EnvironmentProject = "NEXUS_PROJECT";

		public static IReadOnlyDictionary<string, string> GetDefaultEnvironmentVars(ExecutorContext context)
		{
			var vars = new Dictionary<string, string>();
			vars.Add(EnvironmentPipeline, context.Pipeline.Root);
			vars.Add(EnvironmentProject, context.Project?.Root ?? string.Empty);
			return vars;
		}
	}
}
