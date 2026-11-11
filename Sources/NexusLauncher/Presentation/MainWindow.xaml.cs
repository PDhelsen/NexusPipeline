using System.Windows;

namespace NexusLauncher.Presentation
{
	public partial class MainWindow : Window
	{
		public MainWindow(MainContext context)
		{
			InitializeComponent();
			DataContext = context;
		}
	}
}
