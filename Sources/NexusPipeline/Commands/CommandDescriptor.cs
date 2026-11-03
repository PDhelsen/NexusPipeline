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

			var generics = command
				.FindParent(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Command<,>))
				.FindGenerics(new Type[]{ typeof(CommandResult), typeof(CommandArgs) });
			Result = generics[0]; Returned = Result.GetMarkedProperties<CommandResultAttribute>();
			Arguments = generics[1]; Properties = Arguments.GetMarkedProperties<CommandArgumentAttribute>();

			(Constructor, Parameters) = Arguments.FindConstructor(Properties.Select(p => p.Key));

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
	}
}
