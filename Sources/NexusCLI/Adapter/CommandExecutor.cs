using NexusPipeline.Commands;
using NexusPipeline.Pipeline;
using NexusPipeline.Utils;
using System.Text;

namespace NexusCLI.Adapter
{
	public readonly record struct ExecutionResult(
		int ExitCode,
		bool Terminate,
		string Output,
		string Message,
		string Files
	);

	public class CommandExecutor
	{
		private IPipeline _pipeline;
		private ICommands _commands;

		public CommandExecutor(IPipeline pipeline, ICommands commands)
		{
			_pipeline = pipeline;
			_commands = commands;
		}

		public async Task<ExecutionResult> Execute(string cmdline, CancellationToken token = default)
		{
			string[] tokens = Parser.Split(cmdline);
			string commandlet = Parser.ExtractCommandlet(tokens);
			CommandDescriptor descriptor = _commands.GetDescriptor(commandlet);
			ParserArg[] args = Parser.BuildArgs(ref descriptor);
			Dictionary<string, object?>? values = Parser.Parse(tokens, args);

			CommandArgs? arguments = ParseArguments(ref descriptor, values);
			PipelineResult result = await _pipeline.Execute(commandlet, arguments, token);
			string output = ParseResult(ref descriptor, result.Result);
			
			return new ExecutionResult(
				result.ExitCode,
				result.Status >= Status.Quitted,
				output,
				result.Message,
				string.Join(Environment.NewLine, result.Files)
			);
		}

		private CommandArgs? ParseArguments(ref CommandDescriptor descriptor, Dictionary<string, object?>? args)
		{
			if (!descriptor.IsValid() || args == null)
			{
				return null;
			}

			object?[] arguments = new object?[descriptor.Parameters.Count];
			for (var i = 0; i < descriptor.Parameters.Count; ++i)
			{
				var (parameter, index) = descriptor.Parameters[i];
				var (property, attribute) = descriptor.Properties[index];

				if (args.TryGetValue(property.Name, out var value))
				{
					Type expected = parameter.ParameterType;
					Type actual = value?.GetType() ?? expected;
					if (value != null && !expected.IsAssignableFrom(actual))
					{
						throw new CommandException($"Invalid type for argument '{property.Name}'");
					}

					arguments[i] = value;
				}
				else if (attribute.Required)
				{
					throw new CommandException($"Missing required argument '{property.Name}'.");
				}
				else if (parameter.HasDefaultValue)
				{
					arguments[i] = parameter.DefaultValue;
				}
				else if (parameter.ParameterType.IsValueType && Nullable.GetUnderlyingType(parameter.ParameterType) == null)
				{
					arguments[i] = Activator.CreateInstance(parameter.ParameterType);
				}
				else
				{
					arguments[i] = null;
				}
			}

			return (CommandArgs)descriptor.Constructor.Invoke(arguments);
		}

		private string ParseResult(ref CommandDescriptor descriptor, CommandResult? result)
		{
			if (!descriptor.IsValid())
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
	}
}
