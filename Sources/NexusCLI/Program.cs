using NexusCLI.Adapter;
using NexusCLI.Presentation;
using NexusPipeline.Pipeline;
using NexusPipeline.Uitls;

namespace NexusCLI
{
	public class Program
	{
		private static async Task<int> Main(string[] args)
		{
			int exitCode = Constants.ExitCodeSuccess;

			try
			{
				Pipeline pipeline = new Pipeline();
				CommandExecutor executor = new CommandExecutor(pipeline);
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
				exitCode = Constants.ExitCodeError;
			}

			return exitCode;
		}
	}
}
