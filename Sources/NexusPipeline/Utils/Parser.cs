using NexusPipeline.Commands;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using Commandlet = System.CommandLine.Command;
using CommandResult = NexusPipeline.Commands.CommandResult;

namespace NexusPipeline.Utils
{
	public static class Parser
	{
		public struct Arg
		{
			public string Name;
			public Type Type;
			public Option Option;
		}

		public const string Separator = " ";
		public const string SeparatorCollection = ";";
		public const string SeparatorKeyValue = "=";
		private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;

		public static string Join(string[] args)
		{
			return string.Join(Separator, args);
		}

		public static string[] Split(string? line)
		{
			if (string.IsNullOrEmpty(line))
			{
				return Array.Empty<string>();
			}

			return CommandLineParser.SplitCommandLine(line).ToArray();
		}

		public static string BuildCommandline(string? commandlet, Dictionary<string, string> args)
		{
			if (string.IsNullOrEmpty(commandlet))
			{
				return string.Empty;
			}

			StringBuilder result = new StringBuilder();

			result.Append(commandlet);
			foreach (var (key, value) in args)
			{
				result.Append(Separator);
				result.Append($"-{key.ToLower()}");
				result.Append(Separator);
				result.Append($"\"{value}\"");
			}

			return result.ToString();
		}

		public static string ExtractCommandlet(string[] tokens)
		{
			if (tokens.Length == 0)
			{
				return string.Empty;
			}

			string commandlet = tokens.First();
			if (commandlet.StartsWith("-") || commandlet.StartsWith(Separator))
			{
				return string.Empty;
			}

			return commandlet;
		}

		public static Dictionary<string, string> ExtractArgs(string[] tokens)
		{
			if (tokens.Length == 0)
			{
				return new Dictionary<string, string>();
			}

			string commandlet = tokens.First();
			if (commandlet.StartsWith("-") || commandlet.StartsWith(Separator))
			{
				return new Dictionary<string, string>();
			}

			Dictionary<string, string> outputs = new Dictionary<string, string>();
			for (int i = 1; i < tokens.Length; ++i)
			{
				string token = tokens[i];
				if (!token.StartsWith("-"))
				{
					continue;
				}

				string key = token.TrimStart('-');
				if (i + 1 < tokens.Length && !tokens[i + 1].StartsWith("-"))
				{
					outputs[key] = tokens[++i];
				}
				else
				{
					outputs[key] = "true";
				}
			}
			return outputs;
		}

		public static Dictionary<string, object?> ParseCommand(CommandDescriptor? descriptor, string[] tokens)
		{
			if (descriptor == null || !descriptor.IsValid())
			{
				return new Dictionary<string, object?>();
			}

			var command = new Commandlet(descriptor.Commandlet);
			var args = new List<Arg>(descriptor.Properties.Count);

			foreach (var (property, attribute) in descriptor.Properties)
			{
				Type optionType = typeof(Option<>).MakeGenericType(property.PropertyType);
				object[] optionArgs = new object[]
				{
					$"-{property.Name.ToLowerInvariant()}"
				};

				Option? option = (Option?)Activator.CreateInstance(optionType, optionArgs);
				if (option == null)
				{
					continue;
				}

				option.Required = attribute.Required;

				args.Add(new Arg() { Name = property.Name, Type = property.PropertyType, Option = option });
				command.Options.Add(option);
			}

			ParseResult result = command.Parse(tokens);
			if (result.Errors.Count > 0)
			{
				return new Dictionary<string, object?>();
			}

			return args
				.Where(arg => result.GetResult(arg.Option)?.Tokens.Count > 0)
				.ToDictionary(arg => arg.Name, arg => GetValue(result, ref arg), Comparer);
		}

		public static CommandArgs? ParseArguments(CommandDescriptor? descriptor, Dictionary<string, object?> args)
		{
			if (descriptor == null || !descriptor.IsValid() || args == null)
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

		public static Dictionary<string, string> ParseArguments(CommandArgs? args)
		{
			if (args == null)
			{
				return new Dictionary<string, string>();
			}

			Dictionary<string, string> outputs = new Dictionary<string, string>();
			foreach (var property in args.GetType().GetProperties())
			{
				if (property.GetCustomAttribute<CommandArgumentAttribute>() == null)
				{
					continue;
				}

				outputs.Add(property.Name, property.GetValue(args)?.ToString() ?? string.Empty);
			}
			return outputs;
		}

		public static Dictionary<string, string> ParseResult(CommandDescriptor? descriptor, CommandResult? result)
		{
			if (descriptor == null || !descriptor.IsValid() || result == null)
			{
				return new Dictionary<string, string>();
			}

			Dictionary<string, string> outputs = new Dictionary<string, string>();
			foreach (var (property, attribute) in descriptor.Returned)
			{
				object? value = property.GetValue(result);
				outputs.Add(property.Name, value?.ToString() ?? "<none>");
			}

			return outputs;
		}

		public static Dictionary<string, string> ParseResult(CommandResult? result)
		{
			if (result == null)
			{
				return new Dictionary<string, string>();
			}

			Dictionary<string, string> outputs = new Dictionary<string, string>();
			foreach (var property in result.GetType().GetProperties())
			{
				if (property.GetCustomAttribute<CommandResultAttribute>() == null)
				{
					continue;
				}

				outputs.Add(property.Name, property.GetValue(result)?.ToString() ?? string.Empty);
			}
			return outputs;
		}

		public static string[] ParseCommandArgArray(string? cmdArg, string separator = SeparatorCollection)
		{
			if (string.IsNullOrEmpty(cmdArg))
			{
				return Array.Empty<string>();
			}

			cmdArg = cmdArg.TrimEnd();
			if (string.IsNullOrEmpty(cmdArg))
			{
				return Array.Empty<string>();
			}

			return cmdArg.Split(separator);
		}

		public static Dictionary<string, string> ParseCommandArgDict(string? cmdArg, string separatorItem = SeparatorCollection, string separatorKeyValue = SeparatorKeyValue)
		{
			if (string.IsNullOrEmpty(cmdArg))
			{
				return new Dictionary<string, string>();
			}

			cmdArg = cmdArg.TrimEnd();
			if (string.IsNullOrEmpty(cmdArg))
			{
				return new Dictionary<string, string>();
			}

			var result = new Dictionary<string, string>();
			var items = ParseCommandArgArray(cmdArg, separatorItem);
			foreach (var item in items)
			{
				var keyValue = item.Split(separatorKeyValue);
				result.Add(keyValue[0], keyValue[1]);
			}
			return result;
		}

		private static object? GetValue(ParseResult result, ref Arg arg)
		{
			MethodInfo method = typeof(Parser)
				.GetMethod(nameof(GetValue),
					BindingFlags.NonPublic | BindingFlags.Static,
					[typeof(ParseResult), typeof(Option)])!
				.MakeGenericMethod(arg.Type);

			return method.Invoke(null, [result, arg.Option]);
		}

		private static object? GetValue<T>(ParseResult result, Option option)
		{
			return result.GetValue((Option<T>)option);
		}
	}
}
