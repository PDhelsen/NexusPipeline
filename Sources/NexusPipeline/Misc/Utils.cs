namespace NexusPipeline.Misc
{
	public static  class Utils
	{
		public static string Quote(string? value)
		{
			return "\"" + value?.Replace("\"", "\\\"") + "\"";
		}
	}
}
