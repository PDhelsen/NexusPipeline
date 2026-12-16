using NexusCLI.Presentation;
using NexusPipeline;
using NexusPipeline.Misc;
using NexusPipeline.Services;

namespace NexusCLI
{
	public class Program
	{
		private static async Task<int> Main(string[] args)
		{
			int exitCode = ExitCode.Success;
			string project = args.Length > 0 ? args[0] : string.Empty;
			string line = args.Length > 1 ? Parser.Join(args[1..]) : string.Empty;

			Pipeline? pipeline = null;
			CommandLineInterface? cli = null;

			try
			{
				pipeline = CreatePipeline(project);
				cli = CreateCLI(pipeline);

				if (!string.IsNullOrEmpty(line))
				{
					exitCode = await cli.Run(line);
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

		private static Pipeline CreatePipeline(string project)
		{
			Pipeline pipeline = new Pipeline();
			pipeline.Create();

			if (pipeline.Configurations.IsTrackedProject(project))
			{
				pipeline.Configurations.SetActiveProject(project);
			}

			return pipeline;
		}

		private static CommandLineInterface CreateCLI(Pipeline pipeline)
		{
			var cli = pipeline.Services.Create<CommandLineInterface>();

			return cli;
		}
	}
}
