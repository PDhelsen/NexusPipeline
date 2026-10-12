using NexusCLI.Adapter;
using NexusCLI.Presentation;
using NexusPipeline;

namespace NexusCLI
{
	public class Program
	{
		private static async Task<int> Main(string[] args)
		{
			int exitCode = MockPipeline.ExitCodeSuccess;

			try
			{
				CommandExecutor executor = new CommandExecutor();
				using CommandLineInterface cli = new CommandLineInterface(executor);

				if (args.Length > 0)
				{
					exitCode = await cli.Execute(args);
				}
				else
				{
					exitCode = await cli.Run();
				}
			}
			catch (Exception exception)
			{
				Console.Error.WriteLine(exception);
				exitCode = MockPipeline.ExitCodeError;
			}

			return exitCode;
		}
	}
}
