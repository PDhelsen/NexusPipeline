using System.Windows;

namespace NexusLauncher.Presentation
{
	public partial class MainWindow : Window
	{
		public MainWindow(MainModel model)
		{
			InitializeComponent();
			DataContext = model;
		}
	}
}
