namespace NexusPipeline.Commands
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public sealed class CommandAttribute : Attribute
	{
		public string Commandlet { get; }

		public CommandAttribute(string commandlet)
		{
			Commandlet = commandlet;
		}
	}

	[AttributeUsage(AttributeTargets.Property, Inherited = false)]
	public sealed class CommandArgumentAttribute : Attribute
	{
		public bool Required { get; }

		public CommandArgumentAttribute(bool required = false)
		{
			Required = required;
		}
	}

	[AttributeUsage(AttributeTargets.Property, Inherited = false)]
	public sealed class CommandResultAttribute : Attribute
	{
		public CommandResultAttribute()
		{
		}
	}
}
