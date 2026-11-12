using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Commands;
using NexusPipeline.Pipeline;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using NexusPipeline.Utils;
using System.Text;

namespace NexusCLI.Services
{
	public record struct Result(Status Status, int ExitCode);

	[Service(ServiceLifetime.Singleton)]
	public class Runner
	{
		private readonly IPipeline _pipeline;
		private readonly ICommands _commands;
		private readonly IInput _input;
		private readonly ILogger _logger;

		public Runner(IPipeline pipeline, ICommands commands, IInput input, ILogger logger)
		{
			_pipeline = pipeline;
			_commands = commands;
			_input = input;
			_logger = logger;
		}

		public async Task<Result> Execute(string cmdline, CancellationToken cancellable = default)
		{
			string[] tokens = Parser.Split(cmdline);
			string commandlet = Parser.ExtractCommandlet(tokens);
			CommandDescriptor descriptor = _commands.GetDescriptor(commandlet);
			ParserArg[] args = Parser.BuildArgs(ref descriptor);
			Dictionary<string, object?>? values = Parser.Parse(tokens, args);

			if (cancellable == default)
			{
				cancellable = _input.CreateCancellable();
			}

			CommandArgs? arguments = ParseArguments(ref descriptor, values);
			PipelineResult result = await _pipeline.Execute(commandlet, arguments, cancellable);
			string output = ParseResult(ref descriptor, result.Result);

			_input.ReleaseCancellable();

			HandleResult(cmdline, output, result);
			return new Result(result.Status, result.ExitCode);
		}

		private CommandArgs? ParseArguments(ref CommandDescriptor descriptor, Dictionary<string, object?>? args)
		{
			if (!descriptor.IsValid() || args == null)
			{
				return null;
			}

			CommandArgs? instance = (CommandArgs?)Activator.CreateInstance(descriptor.Arguments);
			foreach (var (property, attribute) in descriptor.Properties)
			{
				if (args.TryGetValue(property.Name, out var value))
				{
					property.SetValue(instance, value);
				}
				else if (attribute.Required)
				{
					throw new CommandException($"Missing required argument '{property.Name}'.");
				}
			}

			return instance;
		}

		private string ParseResult(ref CommandDescriptor descriptor, CommandResult? result)
		{
			if (!descriptor.IsValid() || result == null)
			{
				return string.Empty;
			}

			StringBuilder builder = new StringBuilder();
			foreach (var (property, attribute) in descriptor.Returned)
			{
				object? value = property.GetValue(result);
				builder.AppendLine($"{property.Name} = {(value != null ? value.ToString() : "null")}");
			}

			return builder.ToString();
		}

		private void HandleResult(string input, string output, PipelineResult result)
		{
			_logger.Important($"Executed: {input} exited with {result.Status} (ExitCode: {result.ExitCode})");
			_logger.Important("Output:");
			_logger.Info(output);
			if (!string.IsNullOrEmpty(result.Message))
			{
				_logger.Important("Message:");
				_logger.Info(result.Message);
			}
			if (result.Files.Count > 0)
			{
				_logger.Important("Files:");
				_logger.Info(string.Join(Environment.NewLine, result.Files));
			}

			_logger.Log(string.Empty, LoggerStyle.Info, false);
		}
	}
}
