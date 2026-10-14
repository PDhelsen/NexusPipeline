using NexusCLI.Adapter;
using NexusCLI.Presentation;
using NexusPipeline.Pipeline;
using NexusPipeline.Uitls;

namespace NexusCLI
{
	public class Program
	{
		private static Pipeline? _pipeline;

		private static async Task<int> Main(string[] args)
		{
			int exitCode = Constants.ExitCodeSuccess;

			try
			{
				_pipeline = new Pipeline();
				_pipeline.Run();

				var executor = _pipeline.Create<CommandExecutor>();
				using var cli = _pipeline.Create<CommandLineInterface>(executor);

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
				Console.Error.WriteLine(exception.ToString());
				exitCode = Constants.ExitCodeError;
			}
			finally
			{
				_pipeline?.Dispose();
			}

			return exitCode;
		}
	}
}
