using System.Windows;

namespace NexusLauncher.Presentation
{
	public partial class SettingWindow : Window
	{
		public SettingWindow(SettingModel model)
		{
			InitializeComponent();
			DataContext = model;
		}
	}
}
