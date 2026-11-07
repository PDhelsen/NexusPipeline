using NexusCLI.Adapter;
using NexusCLI.Presentation;
using NexusPipeline.Pipeline;
using NexusPipeline.Utils;

namespace NexusCLI
{
	public class Program
	{
		private static Pipeline? _pipeline;

		private static async Task<int> Main(string[] args)
		{
			int exitCode = ExitCode.Success;

			try
			{
				_pipeline = new Pipeline();
				_pipeline.Run();

				var executor = _pipeline.Services.Create<CommandExecutor>();
				using var cli = _pipeline.Services.Create<CommandLineInterface>(executor);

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
				exitCode = ExitCode.Error;
			}
			finally
			{
				_pipeline?.Dispose();
			}

			return exitCode;
		}
	}
}
