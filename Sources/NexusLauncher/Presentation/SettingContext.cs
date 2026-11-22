using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Configuration;
using SharpYaml.Serialization;
using System.Collections.ObjectModel;
using System.Reflection;

namespace NexusLauncher.Presentation
{
	public partial class SettingField : ObservableObject
	{
		public string Label { get; init; } = string.Empty;
		[ObservableProperty] private string _value = string.Empty;
	}

	public partial class SettingItem : ObservableObject
	{
		public string Label { get; init; } = string.Empty;
		public IConfiguration Configuration { get; init; } = null!;
		public ObservableCollection<SettingField> Fields { get; } = new();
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
			SettingItem setting = new SettingItem() { Label = label, Configuration = configuration };

			var fields = configuration.GetType().GetFields();
			foreach (var field in fields)
			{
				if (field.GetCustomAttribute<YamlIncludeAttribute>() == null || Excluded.Contains(field))
				{
					continue;
				}

				setting.Fields.Add(new SettingField { Label = field.Name, Value = field.GetValue(configuration)?.ToString() ?? string.Empty });
			}

			return setting;
		}

		private void ApplySettingsList()
		{
			foreach (var setting in Settings)
			{
				ApplySettings(setting);
			}

			_configurations.Save();
		}

		private void ApplySettings(SettingItem setting)
		{
			var configuration = setting.Configuration;
			var type = configuration.GetType();
			foreach (var field in setting.Fields)
			{
				var member = type.GetField(field.Label);
				if (member == null)
				{
					continue;
				}

				member.SetValue(configuration, Convert.ChangeType(field.Value, member.FieldType));
			}
		}
	}
}
