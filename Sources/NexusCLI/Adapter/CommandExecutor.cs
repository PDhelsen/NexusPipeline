using NexusPipeline.Commands;
using NexusPipeline.Pipeline;
using NexusPipeline.Utils;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace NexusCLI.Adapter
{
	public readonly record struct ExecutionResult(
		string Output,
		int ExitCode,
		bool Terminate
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

		public Task<ExecutionResult> Execute(string? cmdline, CancellationToken token = default) =>
			Execute(!string.IsNullOrEmpty(cmdline) ?
					cmdline.Split(" ", StringSplitOptions.RemoveEmptyEntries) :
					Array.Empty<string>(),
				token);

		public async Task<ExecutionResult> Execute(string[] args, CancellationToken token = default)
		{
			string command = args.Length > 0 ? args[0] : "";
			Dictionary<string, string> values = args
				.Skip(1)
				.Select(arg => arg.Split("=", 2))
				.ToDictionary(parts => parts[0], parts => parts[1]);

			CommandDescriptor descriptor = _commands.GetDescriptor(command);
			CommandArgs? arguments = CreateArgument(ref descriptor, values);
			PipelineResult result = await _pipeline.Execute(command, arguments, token);

			string output = $"Executed: \"{string.Join(" ", args)}\" exited with code {result.ExitCode}.{Environment.NewLine}";
			if (result.Result != null)
			{
				output += $"Result: {ParseResult(ref descriptor, result.Result)}";
			}
			if (!string.IsNullOrEmpty(result.Message))
			{
				output += $"Message: {result.Message}";
			}

			return new ExecutionResult(output, result.ExitCode, result.Status >= Status.Quitted);
		}

		private CommandArgs? CreateArgument(ref CommandDescriptor descriptor, Dictionary<string, string> values)
		{
			if (!descriptor.IsValid())
			{
				return null;
			}

			object?[] arguments = new object?[descriptor.Parameters.Count];
			for (var i = 0; i < descriptor.Parameters.Count; ++i)
			{
				var (parameter, index) = descriptor.Parameters[i];
				var (property, attribute) = descriptor.Properties[index];
				var name = property.Name.ToLower();
				var missing = !values.TryGetValue(name, out var value) || string.IsNullOrEmpty(value);

				if (missing && attribute.Required)
				{
					throw new CommandException($"Missing required argument {name} for command {descriptor.Commandlet}");
				}

				arguments[i] = missing ? GetDefault(parameter) : GetValue(parameter, value!);
			}

			return (CommandArgs)descriptor.Constructor.Invoke(arguments);

			static object? GetDefault(ParameterInfo parameter)
			{
				if (parameter.HasDefaultValue)
				{
					return parameter.DefaultValue;
				}

				Type type = parameter.ParameterType;
				if (type.IsValueType && Nullable.GetUnderlyingType(type) == null)
				{
					return Activator.CreateInstance(type);
				}

				return null;
			}

			static object? GetValue(ParameterInfo parameter, string value)
			{
				Type type = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;

				if (type.IsEnum)
				{
					return Enum.Parse(type, value, ignoreCase: true);
				}

				return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
			}
		}

		private string ParseResult(ref CommandDescriptor descriptor, CommandResult result)
		{
			StringBuilder builder = new StringBuilder();

			builder.AppendLine();
			foreach (var (property, attribute) in descriptor.Returned)
			{
				object? value = property.GetValue(result);
				builder.AppendLine($"{property.Name} = {(value != null ? value.ToString() : "null")}");
			}

			return builder.ToString();
		}
	}
}
