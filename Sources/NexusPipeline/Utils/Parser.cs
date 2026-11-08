using NexusPipeline.Commands;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Reflection;

using Commandlet = System.CommandLine.Command;

namespace NexusPipeline.Utils
{
	public struct ParserArg
	{
		public readonly string Name;
		public readonly Type Type;
		public readonly bool Required;

		internal Option? Option;

		public ParserArg(string name, Type type, bool required)
		{
			Name = name;
			Type = type;
			Required = required;
			Option = null;
		}
	}

	public static class Parser
	{
		public const string Separator = " ";
		private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;

		public static string Join(string[] args)
		{
			return string.Join(Separator, args);
		}

		public static string[] Split(string line)
		{
			return CommandLineParser.SplitCommandLine(line).ToArray();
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

		public static ParserArg[] BuildArgs(ref CommandDescriptor descriptor)
		{
			if (!descriptor.IsValid())
			{
				return Array.Empty<ParserArg>();
			}

			return descriptor.Properties
				.Select(p => new ParserArg(
					p.Key.Name,
					p.Key.PropertyType,
					p.Value.Required))
				.ToArray();
		}

		public static Dictionary<string, object?>? Parse(string[] tokens, ParserArg[] args)
		{
			if (args.Length == 0 || args.Select(a => a.Name).Distinct(Comparer).Count() != args.Length)
			{
				return null;
			}

			var command = new Commandlet(ExtractCommandlet(tokens));
			for (int a = 0; a < args.Length; a++)
			{
				ParserArg arg = args[a];

				Type optionType = typeof(Option<>).MakeGenericType(arg.Type);
				object[] optionArgs = new object[]
				{
					$"-{arg.Name.ToLowerInvariant()}"
				};

				Option? option = (Option?)Activator.CreateInstance(optionType, optionArgs);
				if (option == null)
				{
					return null;
				}

				option.Required = arg.Required;
				command.Options.Add(option);

				arg.Option = option;
				args[a] = arg;
			}

			ParseResult result = command.Parse(tokens);
			if (result.Errors.Count > 0)
			{
				return null;
			}

			return args.ToDictionary(arg => arg.Name, arg => GetValue(result, ref arg), Comparer);
		}

		private static object? GetValue(ParseResult result, ref ParserArg arg)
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
