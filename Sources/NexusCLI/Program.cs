using NexusCLI.Adapter;
using NexusCLI.Presentation;
using NexusPipeline.Pipeline;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;

namespace NexusCLI
{
	public class Program
	{
		private static async Task<int> Main(string[] args)
		{
			int exitCode = ExitCode.Success;
			string line = Parser.Join(args);

			Pipeline? pipeline = null;
			CommandLineInterface? cli = null;

			try
			{
				pipeline = CreatePipeline();
				cli = CreateCLI(pipeline);

				if (!string.IsNullOrEmpty(line))
				{
					exitCode = await cli.Execute(line);
				}
				else
				{
					exitCode = await cli.Run();
				}
			}
			catch (Exception exception)
			{
				pipeline?.Services.GetService<ILogger>().Exception(exception);
				exitCode = ExitCode.Error;
			}
			finally
			{
				pipeline?.Dispose();
			}

			return exitCode;
		}

		private static Pipeline CreatePipeline()
		{
			Pipeline pipeline = new Pipeline();
			pipeline.Run();

			return pipeline;
		}

		private static CommandLineInterface CreateCLI(Pipeline pipeline)
		{
			var services = pipeline.Services;

			var executor = services.Create<CommandExecutor>();
			var cli = services.Create<CommandLineInterface>(executor);

			return cli;
		}
	}
}
