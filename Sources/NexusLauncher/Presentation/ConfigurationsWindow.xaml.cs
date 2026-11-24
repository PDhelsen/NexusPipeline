using System.Windows;

namespace NexusLauncher.Presentation
{
	public partial class SettingWindow : Window
	{
		public SettingWindow(ConfigurationsModel model)
		{
			InitializeComponent();
			DataContext = model;
		}
	}
}
