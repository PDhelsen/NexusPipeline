using NexusPipeline.Configuration;
using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Commands
{
	public interface ICommands
	{
		public CommandDescriptor? GetDescriptor(Type command);
		public CommandDescriptor? GetDescriptor(string commandlet);
		public IReadOnlyCollection<CommandDescriptor> GetAllDescriptors();
	}

	public sealed class CommandsRegistry : ICommands
	{
		private HashSet<CommandDescriptor> _collection = new HashSet<CommandDescriptor>();

		internal void Shutdown()
		{
			_collection.Clear();
		}

		public void AddCommands(Assembly? assembly) => AddCommands(assembly, false);
		public void AddCommands(ConfigurationProject? project) => AddCommands(Reflection.LoadAssembly(project?.Dll), true);
		private void AddCommands(Assembly? assembly, bool project)
		{
			if (project)
			{
				_collection.RemoveWhere(d => d.IsFromProject);
			}

			if (assembly == null)
			{
				return;
			}

			var types = assembly.GetMarkedType<CommandAttribute>();
			foreach (var (type, attribute) in types)
			{
				CommandDescriptor descriptor = new CommandDescriptor(type, attribute, project);
				if (!descriptor.IsValid())
				{
					throw new CommandException($"Invalid info for command {type.Name}");
				}

				_collection.Remove(descriptor);
				_collection.Add(descriptor);
			}
		}

		public CommandDescriptor? GetDescriptor(Type command)
		{
			return _collection.Where(d => d.Command == command).FirstOrDefault();
		}

		public CommandDescriptor? GetDescriptor(string commandlet)
		{
			return _collection.Where(d => d.Commandlet == commandlet).FirstOrDefault();
		}

		public IReadOnlyCollection<CommandDescriptor> GetAllDescriptors()
		{
			return _collection;
		}
	}
}
