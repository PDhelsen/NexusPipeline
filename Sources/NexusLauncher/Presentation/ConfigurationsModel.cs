using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Misc;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using SharpYaml.Serialization;
using System.Collections.ObjectModel;
using System.Reflection;

namespace NexusLauncher.Presentation
{
	public partial class ConfigurationItem : ObservableObject
	{
		public string Label { get; init; } = string.Empty;
		public IConfiguration Configuration { get; init; } = null!;
		public ObjectMemberView Members { get; init; } = null!;
	}

	public partial class ConfigurationsModel : ObservableObject
	{
		private static readonly HashSet<FieldInfo> Excluded = new HashSet<FieldInfo>
		{
			typeof(ConfigurationUser).GetField(nameof(ConfigurationUser.projects))!,
			typeof(ConfigurationUser).GetField(nameof(ConfigurationUser.active))!
		};

		public ObservableCollection<ConfigurationItem> Configurations { get; } = new();

		[ObservableProperty] private ConfigurationItem? _selected = null;

		private readonly IConfigurations _configurations;
		private readonly IRunner _runner;


		public ConfigurationsModel(IConfigurations configurations, IRunner runner)
		{
			_configurations = configurations;
			_runner = runner;

			GenerateConfigurationsList();
		}

		private bool CanRun() => !_runner.IsRunning;

		[RelayCommand(CanExecute = nameof(CanRun))]
		private void SaveConfigurations()
		{
			ApplyConfigurationsList();
		}

		private void GenerateConfigurationsList()
		{
			Configurations.Clear();

			Configurations.Add(GenerateSettings(_configurations.Pipeline, nameof(_configurations.Pipeline)));
			Configurations.Add(GenerateSettings(_configurations.User, nameof(_configurations.User)));
			foreach (var project in _configurations.Projects)
			{
				Configurations.Add(GenerateSettings(project, project.Name));
			}

			Selected = Configurations.FirstOrDefault();

			ConfigurationItem GenerateSettings(IConfiguration configuration, string label)
			{
				return new ConfigurationItem()
				{
					Label = label,
					Configuration = configuration,
					Members = new ObjectMemberView(configuration, MemberKind.Field, info =>
					{
						return info.GetCustomAttribute<YamlIncludeAttribute>() == null || Excluded.Contains(info);
					})
				};
			}
		}

		private void ApplyConfigurationsList()
		{
			foreach (var setting in Configurations)
			{
				setting.Members.Apply();
			}

			_configurations.Save();
		}
	}
}
