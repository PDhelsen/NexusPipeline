using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Commands
{
	public readonly struct CommandDescriptor : IEquatable<CommandDescriptor>
	{
		public Type Command { get; }
		public CommandAttribute Attribute { get; }
		public Type Result { get; }
		public IReadOnlyList<KeyValuePair<PropertyInfo, CommandResultAttribute>> Returned { get; }
		public Type Arguments { get; }
		public IReadOnlyList<KeyValuePair<PropertyInfo, CommandArgumentAttribute>> Properties { get; }
		public ConstructorInfo Constructor { get; }
		public IReadOnlyList<KeyValuePair<ParameterInfo, int>> Parameters { get; }

		public bool IsFromProject { get; }
		public string Commandlet => Attribute?.Commandlet ?? string.Empty;

		public CommandDescriptor(Type command, CommandAttribute attribute, bool project)
		{
			Command = command;
			Attribute = attribute;

			(Result, Arguments) = GetGenerics(Command);
			Returned = Result.GetMarkedProperties<CommandResultAttribute>();
			Properties = Arguments.GetMarkedProperties<CommandArgumentAttribute>();

			(Constructor, Parameters) = GetConstructor(Arguments, Properties);

			IsFromProject = project;
		}

		public bool IsValid()
		{
			return Command != null
				&& Attribute != null
				&& Result != null
				&& Returned != null
				&& Arguments != null
				&& Properties != null
				&& Constructor != null
				&& Parameters != null
				&& !string.IsNullOrWhiteSpace(Commandlet);
		}

		public bool Equals(CommandDescriptor other)
		{
			return StringComparer.OrdinalIgnoreCase.Equals(Commandlet, other.Commandlet);
		}

		public override bool Equals(object? obj)
		{
			return obj is CommandDescriptor other && Equals(other);
		}

		public override int GetHashCode()
		{
			return StringComparer.OrdinalIgnoreCase.GetHashCode(Commandlet);
		}

		public static bool operator ==(CommandDescriptor left, CommandDescriptor right) => left.Equals(right);
		public static bool operator !=(CommandDescriptor left, CommandDescriptor right) => !left.Equals(right);

		private static (Type, Type) GetGenerics(Type type)
		{
			Type? parent = null;
			for (var current = type; current != null; current = current.BaseType)
			{
				if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(Command<,>))
				{
					parent = current;
					break;
				}
			}

			if (parent == null)
			{
				throw new CommandException($"Invalid comment type {type.Name}. It doesn't inherit from Command<TResult, TArgs>");
			}

			var generics = parent.GetGenericArguments();
			if (generics.Length != 2)
			{
				throw new CommandException($"Invalid comment type {type.Name}. It doesn't inherit from Command");
			}

			var result = generics[0];
			if (!typeof(CommandResult).IsAssignableFrom(result))
			{
				throw new CommandException($"{result.Name} must inherit from CommandResult.");
			}

			var argument = generics[1];
			if (!typeof(CommandArgs).IsAssignableFrom(argument))
			{
				throw new CommandException($"{argument.Name} must inherit from CommandArgs.");
			}

			return (result, argument);
		}

		private static (ConstructorInfo, IReadOnlyList<KeyValuePair<ParameterInfo, int>>) GetConstructor(
			Type type, IReadOnlyList<KeyValuePair<PropertyInfo, CommandArgumentAttribute>> Properties)
		{
			var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
			var match = constructors.Where(constructor =>
			{
				var parameters = constructor.GetParameters();
				return parameters.Length == Properties.Count &&
					Properties.All(property => parameters.Any(parameter => Match(parameter, property.Key)));
			}).ToArray();

			if (match.Length != 1)
			{
				throw new CommandException($"{type.Name} doesn't have constructor match all the marked properties");
			}

			var constructor = match[0];
			var parameters = constructor.GetParameters()
				.Select(parameter => 
				{
					var index = Properties
						.Select((property, index) => new { property, index })
						.Where(x => Match(parameter, x.property.Key))
						.Select(x => x.index)
						.Single();

					return new KeyValuePair<ParameterInfo, int>(parameter, index);
					
				})
				.ToArray();

			return (constructor, parameters);

			static bool Match(ParameterInfo parameter, PropertyInfo property)
			{
				return string.Equals(parameter.Name, property.Name, StringComparison.OrdinalIgnoreCase)
					&& property.PropertyType == parameter.ParameterType;
			}
		}
	}
}
