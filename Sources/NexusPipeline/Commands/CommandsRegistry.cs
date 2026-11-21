using NexusPipeline.Configuration;
using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Commands
{
	public interface ICommands
	{
		public CommandDescriptor? GetDescriptor(string commandlet, bool extension = true, bool common = true);
		public IReadOnlyCollection<CommandDescriptor> GetCommonDescriptors();
		public IReadOnlyCollection<CommandDescriptor> GetExtensionDescriptors();
		public IEnumerable<CommandDescriptor> GetAllDescriptors();
	}

	public sealed class CommandsRegistry : ICommands
	{
		private HashSet<CommandDescriptor> _common = new HashSet<CommandDescriptor>();
		private HashSet<CommandDescriptor> _extension = new HashSet<CommandDescriptor>();

		internal void Shutdown()
		{
			_common.Clear();
			_extension.Clear();
		}

		public void AddCommands(Assembly? assembly) => AddCommands(assembly, false);
		public void AddCommands(IConfigurationProject? project) => AddCommands(Reflection.LoadAssembly(project?.Dll), true);
		private void AddCommands(Assembly? assembly, bool extension)
		{
			var collection = extension ? _extension : _common;

			if (extension)
			{
				collection.Clear();
			}

			if (assembly == null)
			{
				return;
			}

			var types = assembly.GetMarkedType<CommandAttribute>();
			foreach (var (type, attribute) in types)
			{
				CommandDescriptor descriptor = new CommandDescriptor(type, attribute, extension);
				if (!descriptor.IsValid())
				{
					throw new CommandException($"Invalid info for command {type.Name}");
				}

				CommandDescriptor? common = GetDescriptor(descriptor.Commandlet, extension: false, common: true);
				if (common != null && extension && !Reflection.IsValidCommandOverride(common, descriptor))
				{
					throw new CommandException($"Invalid command override for {type.Name}");
				}

				collection.Add(descriptor);
			}
		}

		public CommandDescriptor? GetDescriptor(string commandlet, bool extension = true, bool common = true)
		{
			CommandDescriptor? descriptor = null;

			if (extension && descriptor == null)
			{
				descriptor = _extension.Where(d => d.Commandlet == commandlet).FirstOrDefault();
			}
			if (common && descriptor == null)
			{
				descriptor = _common.Where(d => d.Commandlet == commandlet).FirstOrDefault();
			}

			return descriptor;
		}

		public IReadOnlyCollection<CommandDescriptor> GetCommonDescriptors()
		{
			return _common;
		}

		public IReadOnlyCollection<CommandDescriptor> GetExtensionDescriptors()
		{
			return _extension;
		}

		public IEnumerable<CommandDescriptor> GetAllDescriptors()
		{
			foreach (var descriptor in _common)
			{
				yield return descriptor;
			}

			foreach (var descriptor in _extension)
			{
				if (_common.Contains(descriptor))
				{
					continue;
				}

				yield return descriptor;
			}
		}
	}
}
