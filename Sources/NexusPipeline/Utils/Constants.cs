namespace NexusPipeline.Utils
{
	public static class Constants
	{
		public const int ExitCodeSuccess = 0;
		public const int ExitCodeError = -1;
		public const int ExitCodeCancel = 130;

		public static readonly string ConfigurationPipeline = Path.Combine(nameof(Paths.Configs), "Pipeline.pipeline");
		public static readonly string ConfigurationProject = Path.Combine(nameof(Paths.Configs), "Project.pipeline");

		public static readonly string WorkingDirectory = Directory.GetCurrentDirectory();
	}
}
