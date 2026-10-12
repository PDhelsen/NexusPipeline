using NexusLauncher.Adapter;
using System.Windows;

namespace NexusLauncher.Presentation
{
	public partial class MainWindow : Window
	{
		public MainWindow(OperationExecutor executor)
		{
			InitializeComponent();
			DataContext = new MainContext(executor);
		}
	}
}
