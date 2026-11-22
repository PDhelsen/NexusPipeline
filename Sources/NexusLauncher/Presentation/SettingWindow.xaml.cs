using System.Windows;

namespace NexusLauncher.Presentation
{
	public partial class SettingWindow : Window
	{
		public SettingWindow(SettingContext context)
		{
			InitializeComponent();
			DataContext = context;
		}
	}
}
