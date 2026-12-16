using NexusPipeline.Configuration;
using NexusPipeline.Misc;
using System.Reflection;
using System.Runtime.Loader;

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

		private ConfigurationsRegistry _configurations
		{
			get => field ?? throw new FlowException("Executor is not initialized");
			set => field = value;
		}

		private string Folder => Path.Combine(_configurations.Paths.Builds, "extentions");

		internal void Initialize(Pipeline pipeline)
		{
			_configurations = pipeline.Configurations;
			Directory.CreateDirectory(Folder);
		}

		internal void Shutdown()
		{
			_common.Clear();
			_extension.Clear();

			foreach (var file in Directory.EnumerateFiles(Folder))
			{
				try
				{
					File.Delete(file);
				}
				catch
				{
					// Some extension might still be loaded.
					// Or their file is lock at least.
				}
			}
			_configurations = null!;
		}

		public void AddCommands(Assembly? assembly)
		{
			if (assembly == null)
			{
				return;
			}

			AddCommands(_common, assembly, false);
		}

		public void AddCommands(IConfigurationProject? project)
		{
			_extension.Clear();

			if (project == null || !File.Exists(project.Dll))
			{
				return;
			}

			var guid = Guid.NewGuid().ToString();
			var path = Path.Combine(Folder, $"{guid}.dll");
			File.Copy(project.Dll, path);

			var context = new AssemblyLoadContext(guid, true);
			var assembly = Reflection.LoadAssembly(path, context);
			if (assembly == null)
			{
				return;
			}

			AddCommands(_extension, assembly, true);
			context.Unload();
		}

		private void AddCommands(HashSet<CommandDescriptor> collection, Assembly assembly, bool extension)
		{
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
			foreach (var descriptor in _extension)
			{
				yield return descriptor;
			}

			foreach (var descriptor in _common)
			{
				if (_extension.Contains(descriptor))
				{
					continue;
				}

				yield return descriptor;
			}
		}
	}
}
