using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Commands
{
	public sealed class CommandRegistry
	{
		private HashSet<CommandDescriptor> _collection;

		internal CommandRegistry()
		{
			_collection = new HashSet<CommandDescriptor>();
		}

		internal void Dispose()
		{
			_collection.Clear();
		}

		public void AddCommands(Assembly assembly)
		{
			var types = assembly.GetMarkedType<CommandAttribute>();
			foreach (var (type, attribute) in types)
			{
				CommandDescriptor descriptor = new CommandDescriptor(type, attribute);
				if (!descriptor.IsValid())
				{
					throw new CommandException($"Invalid info for command {type.Name}");
				}

				_collection.Remove(descriptor);
				_collection.Add(descriptor);
			}
		}

		public CommandDescriptor GetDescriptor(Type command)
		{
			return _collection.Where(d => d.Command == command).FirstOrDefault();
		}

		public CommandDescriptor GetDescriptor(string commandlet)
		{
			return _collection.Where(d => d.Commandlet == commandlet).FirstOrDefault();
		}
	}
}
