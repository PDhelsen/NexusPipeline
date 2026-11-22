using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Utils;
using NexusPipeline.Configuration;
using SharpYaml.Serialization;
using System.Collections.ObjectModel;
using System.Reflection;

namespace NexusLauncher.Presentation
{
	public partial class SettingItem : ObservableObject
	{
		public string Label { get; init; } = string.Empty;
		public IConfiguration Configuration { get; init; } = null!;
		public ObjectMemberView Members { get; init; } = null!;
	}

	public partial class SettingContext : ObservableObject
	{
		private static readonly HashSet<FieldInfo> Excluded = new HashSet<FieldInfo>
		{
			typeof(ConfigurationUser).GetField(nameof(ConfigurationUser.projects)),
			typeof(ConfigurationUser).GetField(nameof(ConfigurationUser.active))
		};

		public ObservableCollection<SettingItem> Settings { get; } = new();

		[ObservableProperty] private SettingItem? _selected = null;


		private readonly IConfigurations _configurations;

		public SettingContext(IConfigurations configurations)
		{
			_configurations = configurations;

			GenerateSettingsList();
		}

		[RelayCommand]
		private void SaveSettings()
		{
			ApplySettingsList();
		}

		private void GenerateSettingsList()
		{
			Settings.Clear();

			Settings.Add(GenerateSettings(_configurations.Pipeline, nameof(_configurations.Pipeline)));
			Settings.Add(GenerateSettings(_configurations.User, nameof(_configurations.User)));
			foreach (var project in _configurations.Projects)
			{
				Settings.Add(GenerateSettings(project, project.Name));
			}

			Selected = Settings.FirstOrDefault();
		}

		private SettingItem GenerateSettings(IConfiguration configuration, string label)
		{
			return new SettingItem()
			{
				Label = label,
				Configuration = configuration,
				Members = new ObjectMemberView(configuration, MemberKind.Field, info =>
				{
					return info.GetCustomAttribute<YamlIncludeAttribute>() == null || Excluded.Contains(info);
				})
			};
		}

		private void ApplySettingsList()
		{
			foreach (var setting in Settings)
			{
				setting.Members.Apply();
			}

			_configurations.Save();
		}
	}
}
